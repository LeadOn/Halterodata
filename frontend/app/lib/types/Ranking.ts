import type {AthleteDto} from "./AthleteDto";
import type {SeasonDto} from "./Season";

/** Valeur classée : total, points IWF, arraché ou épaulé-jeté. */
export type RankingSort = "total" | "iwf" | "snatch" | "cj";

/** Ligne d'un classement : la meilleure valeur de l'athlète sur la saison. */
export interface RankingRowDto {
  /** Deux valeurs égales partagent le rang. */
  rank: number;
  /** Identité seule : les champs de statistiques y sont `null`. */
  athlete: AthleteDto;
  club: string | null;
  /** Kilogrammes, ou points IWF. */
  value: number;
  competitionId: number;
}

/** Classement d'une catégorie de poids. */
export interface RankingCategoryDto {
  /** Catégorie telle qu'écrite par Scoresheet (« 85 », « >110 »). */
  weight: string;
  /** Nombre d'athlètes classés, au-delà des lignes renvoyées. */
  count: number;
  rows: RankingRowDto[];
}

/** Classements d'une saison (`GET /ranking`), une catégorie de poids par entrée. */
export interface RankingDto {
  season: SeasonDto | null;
  seasons: SeasonDto[];
  sex: string;
  ageGroup: string;
  sortBy: RankingSort;
  /** De la catégorie la plus légère à la plus lourde. */
  categories: RankingCategoryDto[];
}
