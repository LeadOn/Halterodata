/**
 * Clubs : un club n'est pas une entité de l'API, c'est le nom écrit par
 * Scoresheet sur chaque résultat (« ASPTT STRASBOURG »). Ce nom sert
 * d'identifiant, dans l'URL comme dans l'API.
 */
import type {ClubAthleteDto} from "../types/Club";

/** Lien vers la page d'un club ; le nom est encodé (il peut contenir « / »). */
export function getClubLink(name: string): string {
  return `/club/${encodeURIComponent(name)}`;
}

export interface RankedClubAthlete {
  entry: ClubAthleteDto;
  /** Rang au meilleur IWF de la saison, partagé à égalité ; `null` sans IWF. */
  rank: number | null;
}

/**
 * Classe les athlètes d'un club par meilleur IWF, dans l'ordre déjà trié par
 * l'API. Deux IWF égaux partagent le rang.
 */
export function rankClubAthletes(
  athletes: ClubAthleteDto[],
): RankedClubAthlete[] {
  const ranked: RankedClubAthlete[] = [];
  athletes.forEach((entry, index) => {
    const previous = ranked[index - 1];
    const rank =
      entry.bestIwf === null || entry.bestIwf <= 0
        ? null
        : previous && previous.entry.bestIwf === entry.bestIwf
          ? previous.rank
          : index + 1;
    ranked.push({entry, rank});
  });
  return ranked;
}
