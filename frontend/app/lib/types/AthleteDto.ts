import type {StatRecapDto} from "./StatRecapDto";

/**
 * Athlète tel que renvoyé par `GET /athlete/{id}`.
 */
export interface AthleteDto {
  id: number;
  licenceId: number;
  fullName: string | null;
  /** Année de naissance : Scoresheet ne donne que l'année dans les résultats. */
  birthYear: number | null;
  countryCode: string | null;
  currentClub: string | null;
  /**
   * Sexe lu dans la catégorie de ses résultats (« SEN M 85 ») : `M`, `F`, ou
   * `null` si aucune catégorie ne le dit (et pour un athlète imbriqué).
   */
  sex: string | null;
  lastStats: StatRecapDto | null;
  bestStats: StatRecapDto | null;
}
