import type {AthleteDto} from "./AthleteDto";
import type {SeasonDto} from "./Season";
import type {SuccessCountDto} from "./SuccessCount";

/**
 * Club en liste (`GET /club`). Un club n'est pas une entité de l'API : c'est
 * le nom écrit par Scoresheet sur les résultats, qui sert d'identifiant.
 */
export interface ClubSummaryDto {
  name: string;
  athletes: number;
  results: number;
}

/** Athlète d'un club, avec ses meilleures performances de la saison. */
export interface ClubAthleteDto {
  /** Identité seule : les champs de statistiques y sont `null`. */
  athlete: AthleteDto;
  sex: string | null;
  category: string | null;
  bestSnatch: number | null;
  bestCj: number | null;
  bestTotal: number | null;
  bestIwf: number | null;
  competitions: number;
  success: SuccessCountDto;
}

/** Compétition à laquelle le club a participé. */
export interface ClubCompetitionDto {
  id: number;
  name: string | null;
  date: string | null;
  athletes: number;
}

/** Club sur une saison (`GET /club/detail`). */
export interface ClubDto {
  name: string;
  /** `null` si aucun résultat du club n'est rattaché à une saison. */
  season: SeasonDto | null;
  /** Saisons où le club a des résultats, de la plus récente à la plus ancienne. */
  seasons: SeasonDto[];
  /** Athlètes, du meilleur IWF au moins bon. */
  athletes: ClubAthleteDto[];
  /** Compétitions de la saison, de la plus récente à la plus ancienne. */
  competitions: ClubCompetitionDto[];
}
