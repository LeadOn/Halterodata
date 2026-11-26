import type {SeasonDto} from "./Season";
import type {SuccessCountDto} from "./SuccessCount";

/** Nombre de compétitions d'une saison. */
export interface SeasonCountDto {
  season: SeasonDto;
  competitions: number;
}

/** Club noté par la somme des meilleurs IWF de ses athlètes. */
export interface ClubScoreDto {
  name: string;
  score: number;
  /** Nombre d'athlètes comptés dans la note (6 au plus). */
  athletes: number;
}

/** Chiffres de toute la base (`GET /stats`). */
export interface SiteStatsDto {
  competitions: number;
  athletes: number;
  clubs: number;
  results: number;
  /** Saison en cours : celle de la compétition la plus récente. */
  season: SeasonDto | null;
  /** De la saison la plus ancienne à la plus récente. */
  competitionsPerSeason: SeasonCountDto[];
  seasonSuccess: SuccessCountDto;
  topClubs: ClubScoreDto[];
}
