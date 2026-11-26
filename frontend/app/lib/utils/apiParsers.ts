/**
 * Parseurs des réponses de l'API Halterodata.
 *
 * Un parseur par DTO. Ils constituent la source de vérité du contrat côté
 * front : le contrat OpenAPI publié est inexact, ces
 * fonctions sont alignées sur les réponses réellement observées.
 */
import type {AthleteDto} from "../types/AthleteDto";
import type {AthleteResultDto} from "../types/AthleteResult";
import type {
  ClubAthleteDto,
  ClubCompetitionDto,
  ClubDto,
  ClubSummaryDto,
} from "../types/Club";
import type {
  CompetitionDetailedDto,
  CompetitionDto,
} from "../types/Competition";
import type {CompetitionDetail} from "../types/CompetitionDetail";
import type {PaginatedResult} from "../types/PaginatedResult";
import type {
  RankingCategoryDto,
  RankingDto,
  RankingRowDto,
  RankingSort,
} from "../types/Ranking";
import type {SeasonDto} from "../types/Season";
import type {SiteStatsDto} from "../types/SiteStats";
import type {StatRecapDto} from "../types/StatRecapDto";
import type {SuccessCountDto} from "../types/SuccessCount";
import {
  ApiContractError,
  optionalApiDate,
  optionalNumber,
  optionalString,
  requireArray,
  requireBoolean,
  requireNumber,
  requireRecord,
  requireString,
} from "./parse";
import {RANKING_SORTS} from "./ranking";

export function parseStatRecap(value: unknown, path: string): StatRecapDto {
  const raw = requireRecord(value, path);
  return {
    snatch: optionalNumber(raw.snatch, `${path}.snatch`),
    cj: optionalNumber(raw.cj, `${path}.cj`),
    total: optionalNumber(raw.total, `${path}.total`),
    iwf: optionalNumber(raw.iwf, `${path}.iwf`),
    bodyWeight: optionalNumber(raw.bodyWeight, `${path}.bodyWeight`),
    serie: optionalString(raw.serie, `${path}.serie`),
    category: optionalString(raw.category, `${path}.category`),
  };
}

function parseOptionalStatRecap(
  value: unknown,
  path: string,
): StatRecapDto | null {
  return value === null || value === undefined
    ? null
    : parseStatRecap(value, path);
}

export function parseAthlete(value: unknown, path = "athlete"): AthleteDto {
  const raw = requireRecord(value, path);
  return {
    id: requireNumber(raw.id, `${path}.id`),
    licenceId: requireNumber(raw.licenceId, `${path}.licenceId`),
    fullName: optionalString(raw.fullName, `${path}.fullName`),
    birthYear: optionalNumber(raw.birthYear, `${path}.birthYear`),
    countryCode: optionalString(raw.countryCode, `${path}.countryCode`),
    currentClub: optionalString(raw.currentClub, `${path}.currentClub`),
    sex: optionalString(raw.sex, `${path}.sex`),
    lastStats: parseOptionalStatRecap(raw.lastStats, `${path}.lastStats`),
    bestStats: parseOptionalStatRecap(raw.bestStats, `${path}.bestStats`),
  };
}

export function parseCompetition(
  value: unknown,
  path = "competition",
): CompetitionDto {
  const raw = requireRecord(value, path);
  return {
    id: requireNumber(raw.id, `${path}.id`),
    scoresheetId: requireNumber(raw.scoresheetId, `${path}.scoresheetId`),
    seasonId: optionalNumber(raw.seasonId, `${path}.seasonId`),
    name: optionalString(raw.name, `${path}.name`),
    gender: requireNumber(raw.gender, `${path}.gender`),
    league: optionalString(raw.league, `${path}.league`),
    type: requireBoolean(raw.type, `${path}.type`),
    date: optionalApiDate(raw.date, `${path}.date`),
    state: requireNumber(raw.state, `${path}.state`),
  };
}

export function parseCompetitionDetail(
  value: unknown,
  path: string,
): CompetitionDetail {
  const raw = requireRecord(value, path);
  return {
    club: optionalString(raw.club, `${path}.club`),
    countryCode: optionalString(raw.countryCode, `${path}.countryCode`),
    bodyWeight: optionalNumber(raw.bodyWeight, `${path}.bodyWeight`),
    snatch1: optionalNumber(raw.snatch1, `${path}.snatch1`),
    snatch2: optionalNumber(raw.snatch2, `${path}.snatch2`),
    snatch3: optionalNumber(raw.snatch3, `${path}.snatch3`),
    bestSnatch: optionalNumber(raw.bestSnatch, `${path}.bestSnatch`),
    cj1: optionalNumber(raw.cj1, `${path}.cj1`),
    cj2: optionalNumber(raw.cj2, `${path}.cj2`),
    cj3: optionalNumber(raw.cj3, `${path}.cj3`),
    bestCj: optionalNumber(raw.bestCj, `${path}.bestCj`),
    total: optionalNumber(raw.total, `${path}.total`),
    serie: optionalString(raw.serie, `${path}.serie`),
    category: optionalString(raw.category, `${path}.category`),
    iwf: optionalNumber(raw.iwf, `${path}.iwf`),
    athlete:
      raw.athlete === null || raw.athlete === undefined
        ? null
        : parseAthlete(raw.athlete, `${path}.athlete`),
  };
}

export function parseDetailedCompetition(
  value: unknown,
  path = "competition",
): CompetitionDetailedDto {
  const raw = requireRecord(value, path);
  const details =
    raw.details === null || raw.details === undefined
      ? []
      : requireArray(raw.details, `${path}.details`).map((detail, index) =>
          parseCompetitionDetail(detail, `${path}.details[${index}]`),
        );

  return {...parseCompetition(raw, path), details};
}

/** Enveloppe de pagination, paramétrée par le parseur de ses éléments. */
export function parsePaginatedResult<T>(
  value: unknown,
  parseItem: (item: unknown, path: string) => T,
  path = "response",
): PaginatedResult<T> {
  const raw = requireRecord(value, path);
  return {
    page: requireNumber(raw.page, `${path}.page`),
    resultsPerPage: requireNumber(raw.resultsPerPage, `${path}.resultsPerPage`),
    total: requireNumber(raw.total, `${path}.total`),
    results: requireArray(raw.results, `${path}.results`).map((item, index) =>
      parseItem(item, `${path}.results[${index}]`),
    ),
  };
}

/** Tableau dont chaque élément passe par `parseItem`. */
function parseList<T>(
  value: unknown,
  parseItem: (item: unknown, path: string) => T,
  path: string,
): T[] {
  return requireArray(value, path).map((item, index) =>
    parseItem(item, `${path}[${index}]`),
  );
}

export function parseSeason(value: unknown, path: string): SeasonDto {
  const raw = requireRecord(value, path);
  return {
    id: requireNumber(raw.id, `${path}.id`),
    name: requireString(raw.name, `${path}.name`),
  };
}

function parseOptionalSeason(value: unknown, path: string): SeasonDto | null {
  return value === null || value === undefined
    ? null
    : parseSeason(value, path);
}

export function parseSuccessCount(
  value: unknown,
  path: string,
): SuccessCountDto {
  const raw = requireRecord(value, path);
  return {
    snatchMade: requireNumber(raw.snatchMade, `${path}.snatchMade`),
    snatchAttempted: requireNumber(
      raw.snatchAttempted,
      `${path}.snatchAttempted`,
    ),
    cjMade: requireNumber(raw.cjMade, `${path}.cjMade`),
    cjAttempted: requireNumber(raw.cjAttempted, `${path}.cjAttempted`),
  };
}

export function parseAthleteResult(
  value: unknown,
  path: string,
): AthleteResultDto {
  const raw = requireRecord(value, path);
  const num = (key: string) => optionalNumber(raw[key], `${path}.${key}`);
  return {
    competitionId: requireNumber(raw.competitionId, `${path}.competitionId`),
    competitionName: optionalString(
      raw.competitionName,
      `${path}.competitionName`,
    ),
    league: optionalString(raw.league, `${path}.league`),
    date: optionalApiDate(raw.date, `${path}.date`),
    season: parseOptionalSeason(raw.season, `${path}.season`),
    club: optionalString(raw.club, `${path}.club`),
    category: optionalString(raw.category, `${path}.category`),
    serie: optionalString(raw.serie, `${path}.serie`),
    bodyWeight: num("bodyWeight"),
    snatch1: num("snatch1"),
    snatch2: num("snatch2"),
    snatch3: num("snatch3"),
    bestSnatch: num("bestSnatch"),
    cj1: num("cj1"),
    cj2: num("cj2"),
    cj3: num("cj3"),
    bestCj: num("bestCj"),
    total: num("total"),
    iwf: num("iwf"),
    rank: num("rank"),
  };
}

export function parseAthleteResults(
  value: unknown,
  path = "results",
): AthleteResultDto[] {
  return parseList(value, parseAthleteResult, path);
}

export function parseClubSummary(value: unknown, path: string): ClubSummaryDto {
  const raw = requireRecord(value, path);
  return {
    name: requireString(raw.name, `${path}.name`),
    athletes: requireNumber(raw.athletes, `${path}.athletes`),
    results: requireNumber(raw.results, `${path}.results`),
  };
}

function parseClubAthlete(value: unknown, path: string): ClubAthleteDto {
  const raw = requireRecord(value, path);
  return {
    athlete: parseAthlete(raw.athlete, `${path}.athlete`),
    sex: optionalString(raw.sex, `${path}.sex`),
    category: optionalString(raw.category, `${path}.category`),
    bestSnatch: optionalNumber(raw.bestSnatch, `${path}.bestSnatch`),
    bestCj: optionalNumber(raw.bestCj, `${path}.bestCj`),
    bestTotal: optionalNumber(raw.bestTotal, `${path}.bestTotal`),
    bestIwf: optionalNumber(raw.bestIwf, `${path}.bestIwf`),
    competitions: requireNumber(raw.competitions, `${path}.competitions`),
    success: parseSuccessCount(raw.success, `${path}.success`),
  };
}

function parseClubCompetition(
  value: unknown,
  path: string,
): ClubCompetitionDto {
  const raw = requireRecord(value, path);
  return {
    id: requireNumber(raw.id, `${path}.id`),
    name: optionalString(raw.name, `${path}.name`),
    date: optionalApiDate(raw.date, `${path}.date`),
    athletes: requireNumber(raw.athletes, `${path}.athletes`),
  };
}

export function parseClub(value: unknown, path = "club"): ClubDto {
  const raw = requireRecord(value, path);
  return {
    name: requireString(raw.name, `${path}.name`),
    season: parseOptionalSeason(raw.season, `${path}.season`),
    seasons: parseList(raw.seasons, parseSeason, `${path}.seasons`),
    athletes: parseList(raw.athletes, parseClubAthlete, `${path}.athletes`),
    competitions: parseList(
      raw.competitions,
      parseClubCompetition,
      `${path}.competitions`,
    ),
  };
}

function parseRankingSortField(value: unknown, path: string): RankingSort {
  const raw = requireString(value, path);
  const sort = RANKING_SORTS.find((candidate) => candidate.value === raw);
  if (!sort) {
    throw new ApiContractError(path, `tri inconnu « ${raw} »`);
  }
  return sort.value;
}

function parseRankingRow(value: unknown, path: string): RankingRowDto {
  const raw = requireRecord(value, path);
  return {
    rank: requireNumber(raw.rank, `${path}.rank`),
    athlete: parseAthlete(raw.athlete, `${path}.athlete`),
    club: optionalString(raw.club, `${path}.club`),
    value: requireNumber(raw.value, `${path}.value`),
    competitionId: requireNumber(raw.competitionId, `${path}.competitionId`),
  };
}

function parseRankingCategory(
  value: unknown,
  path: string,
): RankingCategoryDto {
  const raw = requireRecord(value, path);
  return {
    weight: requireString(raw.weight, `${path}.weight`),
    count: requireNumber(raw.count, `${path}.count`),
    rows: parseList(raw.rows, parseRankingRow, `${path}.rows`),
  };
}

export function parseRanking(value: unknown, path = "ranking"): RankingDto {
  const raw = requireRecord(value, path);
  return {
    season: parseOptionalSeason(raw.season, `${path}.season`),
    seasons: parseList(raw.seasons, parseSeason, `${path}.seasons`),
    sex: requireString(raw.sex, `${path}.sex`),
    ageGroup: requireString(raw.ageGroup, `${path}.ageGroup`),
    sortBy: parseRankingSortField(raw.sortBy, `${path}.sortBy`),
    categories: parseList(
      raw.categories,
      parseRankingCategory,
      `${path}.categories`,
    ),
  };
}

export function parseSiteStats(value: unknown, path = "stats"): SiteStatsDto {
  const raw = requireRecord(value, path);
  return {
    competitions: requireNumber(raw.competitions, `${path}.competitions`),
    athletes: requireNumber(raw.athletes, `${path}.athletes`),
    clubs: requireNumber(raw.clubs, `${path}.clubs`),
    results: requireNumber(raw.results, `${path}.results`),
    season: parseOptionalSeason(raw.season, `${path}.season`),
    competitionsPerSeason: parseList(
      raw.competitionsPerSeason,
      (item, itemPath) => {
        const entry = requireRecord(item, itemPath);
        return {
          season: parseSeason(entry.season, `${itemPath}.season`),
          competitions: requireNumber(
            entry.competitions,
            `${itemPath}.competitions`,
          ),
        };
      },
      `${path}.competitionsPerSeason`,
    ),
    seasonSuccess: parseSuccessCount(
      raw.seasonSuccess,
      `${path}.seasonSuccess`,
    ),
    topClubs: parseList(
      raw.topClubs,
      (item, itemPath) => {
        const entry = requireRecord(item, itemPath);
        return {
          name: requireString(entry.name, `${itemPath}.name`),
          score: requireNumber(entry.score, `${itemPath}.score`),
          athletes: requireNumber(entry.athletes, `${itemPath}.athletes`),
        };
      },
      `${path}.topClubs`,
    ),
  };
}
