import type {RankingDto, RankingSort} from "../types/Ranking";
import type {SiteStatsDto} from "../types/SiteStats";
import {parseRanking, parseSiteStats} from "../utils/apiParsers";
import {apiRequest} from "./config";

export interface RankingParams {
  season?: number;
  sex: "M" | "F";
  sortBy: RankingSort;
  /** Lignes par catégorie (100 au plus). */
  top?: number;
  /** Une seule catégorie de poids (« 85 », « >110 »). */
  weight?: string;
  ageGroup?: string;
}

/** `GET /ranking` : classements d'une saison, une catégorie de poids par entrée. */
export function getRankings({
  season,
  sex,
  sortBy,
  top = 5,
  weight,
  ageGroup = "SEN",
}: RankingParams): Promise<RankingDto> {
  return apiRequest("/ranking", parseRanking, {
    query: {
      sex,
      sortBy,
      top,
      ageGroup,
      ...(season ? {season} : {}),
      ...(weight ? {weight} : {}),
    },
  });
}

/** `GET /stats` : chiffres de la base et de la saison en cours. */
export function getSiteStats(): Promise<SiteStatsDto> {
  return apiRequest("/stats", parseSiteStats);
}
