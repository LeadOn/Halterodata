import type {AthleteDto} from "../types/AthleteDto";
import type {AthleteResultDto} from "../types/AthleteResult";
import type {PaginatedResult} from "../types/PaginatedResult";
import {
  parseAthlete,
  parseAthleteResults,
  parsePaginatedResult,
} from "../utils/apiParsers";
import {apiRequest, toSearchQuery} from "./config";
import type {SearchParams} from "./config";

/**
 * `GET /athlete/{id}`
 *
 * @throws Erreur Nuxt 404 si l'athlète n'existe pas.
 */
export function getAthleteById(id: number): Promise<AthleteDto> {
  return apiRequest(`/athlete/${id}`, parseAthlete);
}

/**
 * `GET /athlete/{id}/result` : tous les résultats, du plus récent au plus
 * ancien, avec essais, saison et rang.
 *
 * @throws Erreur Nuxt 404 si l'athlète n'existe pas.
 */
export function getAthleteResults(id: number): Promise<AthleteResultDto[]> {
  return apiRequest(`/athlete/${id}/result`, parseAthleteResults);
}

function parseAthletePage(value: unknown): PaginatedResult<AthleteDto> {
  return parsePaginatedResult(value, parseAthlete);
}

/**
 * `GET /athlete` : athlètes triés par nom. Les mots-clés cherchent chaque mot
 * dans le nom, dans n'importe quel ordre, ou un numéro de licence entier.
 * Chaque athlète porte son club actuel ; ses statistiques y sont `null`.
 */
export function getAthletes(
  params: SearchParams = {},
): Promise<PaginatedResult<AthleteDto>> {
  return apiRequest("/athlete", parseAthletePage, {
    query: toSearchQuery(params),
  });
}
