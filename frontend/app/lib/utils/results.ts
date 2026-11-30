/**
 * Résultats d'une compétition : regroupement par catégorie et série,
 * classement et compteurs.
 *
 * L'API renvoie l'intégralité des résultats d'une compétition en une seule
 * réponse : le classement est donc calculé sur toute la catégorie, avant le
 * filtre et la pagination de la page.
 */
import type {CompetitionDetail} from "../types/CompetitionDetail";
import {positiveOrNull} from "./sort";
import type {SortDirection, SortValue} from "./sort";

export interface RankedDetail {
  detail: CompetitionDetail;
  /** Libellé du groupe (« Seniors 81 kg – Série A »). */
  group: string;
  /** Rang dans le groupe au total, `null` sans total (aucun essai réussi). */
  rank: number | null;
}

export type Medal = "gold" | "silver" | "bronze";

const DEFAULT_GROUP = "Général";

/** Libellé de groupe d'un résultat : catégorie et série. */
export function getGroupKey(detail: CompetitionDetail): string {
  const parts = [detail.category, detail.serie].filter(Boolean);
  return parts.length > 0 ? parts.join(" – ") : DEFAULT_GROUP;
}

function validTotal(detail: CompetitionDetail): number | null {
  return detail.total !== null && detail.total > 0 ? detail.total : null;
}

/**
 * Classe les résultats par total décroissant dans chaque groupe.
 *
 * Les groupes gardent l'ordre de l'API. Deux totaux égaux partagent le même
 * rang (1, 2, 2, 4) : l'API ne fournit pas de quoi les départager. Un
 * athlète sans total n'est pas classé et passe en fin de groupe.
 */
export function rankDetails(details: CompetitionDetail[]): RankedDetail[] {
  const groups = new Map<string, CompetitionDetail[]>();
  for (const detail of details) {
    const key = getGroupKey(detail);
    const group = groups.get(key);
    if (group) group.push(detail);
    else groups.set(key, [detail]);
  }

  const ranked: RankedDetail[] = [];
  for (const [group, entries] of groups) {
    const totals = entries.map(validTotal);
    const withRanks = entries.map((detail, index) => {
      const total = totals[index] ?? null;
      const rank =
        total === null
          ? null
          : 1 +
            totals.filter((other) => other !== null && other > total).length;
      return {detail, group, rank};
    });
    // Tri stable : à rang égal, l'ordre de l'API est conservé.
    withRanks.sort(
      (a, b) =>
        (a.rank ?? Number.POSITIVE_INFINITY) -
        (b.rank ?? Number.POSITIVE_INFINITY),
    );
    ranked.push(...withRanks);
  }
  return ranked;
}

/** Regroupe une liste déjà classée, dans son ordre, pour l'affichage. */
export function groupRankedDetails(
  ranked: RankedDetail[],
): [string, RankedDetail[]][] {
  const groups = new Map<string, RankedDetail[]>();
  for (const entry of ranked) {
    const group = groups.get(entry.group);
    if (group) group.push(entry);
    else groups.set(entry.group, [entry]);
  }
  return Array.from(groups.entries());
}

/** Médaille du podium, ou `null` au-delà de la 3e place. */
export function getMedal(rank: number | null): Medal | null {
  switch (rank) {
    case 1:
      return "gold";
    case 2:
      return "silver";
    case 3:
      return "bronze";
    default:
      return null;
  }
}

/** Compteurs affichés en tête de la page compétition. */
export function countResults(details: CompetitionDetail[]): {
  participants: number;
  groups: number;
  clubs: number;
} {
  const clubs = new Set(details.map((detail) => detail.club).filter(Boolean));
  return {
    participants: details.length,
    groups: new Set(details.map(getGroupKey)).size,
    clubs: clubs.size,
  };
}

/**
 * Colonnes triables du tableau de résultats : valeur de tri et sens du
 * premier clic. Sans tri choisi, le tableau reste groupé par catégorie et
 * classé au total.
 */
export const RESULT_SORTS = {
  name: {get: ({detail}) => detail.athlete?.fullName ?? null, first: "asc"},
  club: {get: ({detail}) => detail.club, first: "asc"},
  bodyWeight: {
    get: ({detail}) => positiveOrNull(detail.bodyWeight),
    first: "desc",
  },
  snatch: {get: ({detail}) => positiveOrNull(detail.bestSnatch), first: "desc"},
  cj: {get: ({detail}) => positiveOrNull(detail.bestCj), first: "desc"},
  total: {get: ({detail}) => positiveOrNull(detail.total), first: "desc"},
  iwf: {get: ({detail}) => positiveOrNull(detail.iwf), first: "desc"},
} satisfies Record<
  string,
  {get: (entry: RankedDetail) => SortValue; first: SortDirection}
>;

export type ResultSortKey = keyof typeof RESULT_SORTS;
