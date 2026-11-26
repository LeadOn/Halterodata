import type {ClubDto, ClubSummaryDto} from "../types/Club";
import type {PaginatedResult} from "../types/PaginatedResult";
import {
  parseClub,
  parseClubSummary,
  parsePaginatedResult,
} from "../utils/apiParsers";
import {apiRequest, toSearchQuery} from "./config";
import type {SearchParams} from "./config";

function parseClubPage(value: unknown): PaginatedResult<ClubSummaryDto> {
  return parsePaginatedResult(value, parseClubSummary);
}

/** `GET /club` : clubs triés par nom, filtrés par mots-clés. */
export function getClubs(
  params: SearchParams = {},
): Promise<PaginatedResult<ClubSummaryDto>> {
  return apiRequest("/club", parseClubPage, {query: toSearchQuery(params)});
}

/**
 * `GET /club/detail` : un club sur une saison, la plus récente par défaut.
 *
 * Le nom passe en paramètre de requête : il peut contenir une barre oblique.
 *
 * @throws Erreur Nuxt 404 si aucun résultat ne porte ce nom de club.
 */
export function getClub(name: string, season?: number): Promise<ClubDto> {
  return apiRequest("/club/detail", parseClub, {
    query: {name, ...(season ? {season} : {})},
  });
}
