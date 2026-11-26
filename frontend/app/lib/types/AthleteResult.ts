import type {SeasonDto} from "./Season";

/**
 * Résultat d'un athlète (`GET /athlete/{id}/result`), avec sa compétition et
 * son rang.
 *
 * Les essais suivent la convention Scoresheet : positif = réussi, négatif =
 * manqué, 0/`null` = non tenté. Les meilleurs mouvements et le total sont
 * ceux de Scoresheet : ne pas les recalculer à partir des essais (en U13, le
 * meilleur arraché n'est pas le meilleur essai).
 */
export interface AthleteResultDto {
  competitionId: number;
  competitionName: string | null;
  league: string | null;
  /** Date ISO renvoyée par l'API, non parsée. */
  date: string | null;
  /** `null` si la compétition n'est rattachée à aucune saison. */
  season: SeasonDto | null;
  club: string | null;
  category: string | null;
  serie: string | null;
  /** `null` : athlète inscrit mais pas pesé, sans performance. */
  bodyWeight: number | null;
  snatch1: number | null;
  snatch2: number | null;
  snatch3: number | null;
  bestSnatch: number | null;
  cj1: number | null;
  cj2: number | null;
  cj3: number | null;
  bestCj: number | null;
  total: number | null;
  iwf: number | null;
  /** Rang au total dans sa catégorie et sa série, `null` sans total. */
  rank: number | null;
}
