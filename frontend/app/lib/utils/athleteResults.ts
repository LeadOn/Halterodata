/**
 * Statistiques d'un athlète calculées à partir de tous ses résultats
 * (`GET /athlete/{id}/result`) : meilleurs de chaque saison, records,
 * réussite des essais.
 *
 * Les meilleurs mouvements et le total viennent de Scoresheet ; seuls les
 * taux de réussite lisent les essais (positif = réussi, négatif = manqué,
 * 0/`null` = non tenté).
 */
import type {AthleteResultDto} from "../types/AthleteResult";
import type {SeasonDto} from "../types/Season";
import {formatKg, formatScore} from "./format";

/** Mesure suivie : un mouvement, le total ou les points IWF. */
export type Lift = "snatch" | "cj" | "total" | "iwf";

export const LIFTS: readonly {key: Lift; label: string; unit: string}[] = [
  {key: "snatch", label: "Arraché", unit: "kg"},
  {key: "cj", label: "Épaulé-jeté", unit: "kg"},
  {key: "total", label: "Total", unit: "kg"},
  {key: "iwf", label: "Points IWF", unit: "pts"},
];

/** Valeur d'une mesure mise en forme : « 135 kg », ou « 348,2 » pour les points. */
export function formatLift(value: number | null, lift: Lift): string {
  return lift === "iwf" ? formatScore(value) : formatKg(value);
}

/** Valeur d'une mesure sur un résultat, `null` si absente ou nulle. */
export function getLiftValue(
  result: AthleteResultDto,
  lift: Lift,
): number | null {
  const value = {
    snatch: result.bestSnatch,
    cj: result.bestCj,
    total: result.total,
    iwf: result.iwf,
  }[lift];
  return value !== null && value > 0 ? value : null;
}

/** Meilleure valeur d'une mesure et le résultat où elle a été réalisée. */
export interface Best {
  value: number;
  result: AthleteResultDto;
}

/**
 * Meilleure valeur d'une mesure sur des résultats. À égalité, la plus
 * ancienne l'emporte : c'est là que le record a été établi.
 */
export function getBest(results: AthleteResultDto[], lift: Lift): Best | null {
  let best: Best | null = null;
  for (const result of results) {
    const value = getLiftValue(result, lift);
    if (value === null) continue;
    const older = (result.date ?? "") < (best?.result.date ?? "");
    if (!best || value > best.value || (value === best.value && older)) {
      best = {value, result};
    }
  }
  return best;
}

/** Saisons présentes dans les résultats, de la plus récente à la plus ancienne. */
export function getSeasons(results: AthleteResultDto[]): SeasonDto[] {
  const seasons = new Map<number, {season: SeasonDto; last: string}>();
  for (const result of results) {
    if (!result.season) continue;
    const date = result.date ?? "";
    const known = seasons.get(result.season.id);
    if (!known || date > known.last) {
      seasons.set(result.season.id, {season: result.season, last: date});
    }
  }
  return [...seasons.values()]
    .sort((a, b) => b.last.localeCompare(a.last))
    .map(({season}) => season);
}

/** Résultats d'une saison ; `null` les garde tous. */
export function filterBySeason(
  results: AthleteResultDto[],
  seasonId: number | null,
): AthleteResultDto[] {
  if (seasonId === null) return results;
  return results.filter((result) => result.season?.id === seasonId);
}

export interface SeasonBests {
  season: SeasonDto;
  competitions: number;
  bests: Record<Lift, number | null>;
}

/** Meilleures valeurs de chaque saison, de la plus ancienne à la plus récente. */
export function getSeasonBests(results: AthleteResultDto[]): SeasonBests[] {
  return getSeasons(results)
    .reverse()
    .map((season) => {
      const ofSeason = filterBySeason(results, season.id);
      const bests = Object.fromEntries(
        LIFTS.map(({key}) => [key, getBest(ofSeason, key)?.value ?? null]),
      ) as Record<Lift, number | null>;
      return {
        season,
        competitions: new Set(ofSeason.map((result) => result.competitionId))
          .size,
        bests,
      };
    });
}

export interface RecordComparison {
  lift: (typeof LIFTS)[number];
  season: Best | null;
  record: Best | null;
  /** Vrai si le meilleur de la saison est le record (égalé ou battu). */
  isRecord: boolean;
  /** Part du record atteinte, en pourcentage entier. */
  percent: number | null;
}

/** Meilleur de la saison face au record personnel, pour chaque mesure. */
export function compareSeasonToRecords(
  results: AthleteResultDto[],
  seasonId: number | null,
): RecordComparison[] {
  const ofSeason = filterBySeason(results, seasonId);
  return LIFTS.map((lift) => {
    const season = getBest(ofSeason, lift.key);
    const record = getBest(results, lift.key);
    return {
      lift,
      season,
      record,
      isRecord:
        season !== null && record !== null && season.value >= record.value,
      percent:
        season && record
          ? Math.round((season.value / record.value) * 100)
          : null,
    };
  });
}

export interface Rate {
  made: number;
  attempted: number;
}

export interface AttemptRates {
  /** 1, 2 ou 3. */
  attempt: number;
  snatch: Rate;
  cj: Rate;
}

function countAttempt(rate: Rate, value: number | null): void {
  if (value === null || value === 0) return;
  rate.attempted += 1;
  if (value > 0) rate.made += 1;
}

/** Réussite par mouvement et par essai (1er, 2e, 3e). */
export function getSuccessRates(results: AthleteResultDto[]): {
  snatch: Rate;
  cj: Rate;
  byAttempt: AttemptRates[];
} {
  const byAttempt: AttemptRates[] = [1, 2, 3].map((attempt) => ({
    attempt,
    snatch: {made: 0, attempted: 0},
    cj: {made: 0, attempted: 0},
  }));
  for (const result of results) {
    const snatches = [result.snatch1, result.snatch2, result.snatch3];
    const cjs = [result.cj1, result.cj2, result.cj3];
    byAttempt.forEach((rates, index) => {
      countAttempt(rates.snatch, snatches[index] ?? null);
      countAttempt(rates.cj, cjs[index] ?? null);
    });
  }
  const sum = (lift: "snatch" | "cj"): Rate =>
    byAttempt.reduce(
      (total, rates) => ({
        made: total.made + rates[lift].made,
        attempted: total.attempted + rates[lift].attempted,
      }),
      {made: 0, attempted: 0},
    );
  return {snatch: sum("snatch"), cj: sum("cj"), byAttempt};
}

/** Taux de réussite en pourcentage entier, `null` sans essai tenté. */
export function toPercent({made, attempted}: Rate): number | null {
  return attempted > 0 ? Math.round((made / attempted) * 100) : null;
}
