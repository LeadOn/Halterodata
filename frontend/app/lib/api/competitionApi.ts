import type {
  CompetitionDetailedDto,
  CompetitionDto,
} from "../types/Competition";
import type {PaginatedResult} from "../types/PaginatedResult";
import {
  parseCompetition,
  parseDetailedCompetition,
  parsePaginatedResult,
} from "../utils/apiParsers";
import {apiRequest, toSearchQuery} from "./config";
import type {SearchParams} from "./config";

function parseCompetitionPage(value: unknown): PaginatedResult<CompetitionDto> {
  return parsePaginatedResult(value, parseCompetition);
}

/** `GET /competition` */
export function getCompetitions(
  params: SearchParams = {},
): Promise<PaginatedResult<CompetitionDto>> {
  return apiRequest("/competition", parseCompetitionPage, {
    query: toSearchQuery(params),
  });
}

/**
 * `GET /competition/{id}`
 *
 * @throws Erreur Nuxt 404 si la compétition n'existe pas.
 */
export function getCompetitionById(
  competitionId: number,
): Promise<CompetitionDetailedDto> {
  return apiRequest(`/competition/${competitionId}`, parseDetailedCompetition);
}
