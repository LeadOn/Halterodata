import {describe, expect, it} from "vitest";
import {
  parseAthlete,
  parseAthleteResults,
  parseClub,
  parseCompetition,
  parseDetailedCompetition,
  parsePaginatedResult,
  parseRanking,
  parseSiteStats,
} from "~/lib/utils/apiParsers";
import {ApiContractError} from "~/lib/utils/parse";

/** Réponse réelle de `GET /athlete/1` (capturée le 16/09/2026). */
const athleteResponse = {
  id: 1,
  licenceId: 137264,
  fullName: "Bastien BONNAMANT",
  birthYear: 1996,
  countryCode: "FR",
  currentClub: "ASPTT STRASBOURG",
  sex: null,
  lastStats: {
    snatch: 121,
    cj: 154,
    total: 275,
    iwf: 354.52,
    bodyWeight: 78.75,
    serie: "NAT",
    category: "SEN M 79",
  },
  bestStats: {
    snatch: 135,
    cj: 166,
    total: 300,
    iwf: 371.55,
    bodyWeight: null,
    serie: null,
    category: null,
  },
};

/** Réponse réelle de `GET /competition?page=1&size=2`. */
const competitionListResponse = {
  page: 1,
  resultsPerPage: 2,
  total: 10148,
  results: [
    {
      id: 9984,
      scoresheetId: 13944,
      seasonId: 7,
      name: "REU - Chpt Ligue - Saint-pierre",
      gender: 0,
      league: "REUNION",
      type: false,
      date: "2026-08-08T00:00:00",
      state: 0,
    },
  ],
};

describe("parseAthlete", () => {
  it("parse la réponse réelle de l'API", () => {
    const athlete = parseAthlete(athleteResponse);

    expect(athlete.id).toBe(1);
    expect(athlete.fullName).toBe("Bastien BONNAMANT");
    expect(athlete.lastStats?.total).toBe(275);
  });

  it("lit l'année de naissance", () => {
    expect(parseAthlete(athleteResponse).birthYear).toBe(1996);
  });

  it("accepte une année de naissance absente", () => {
    expect(
      parseAthlete({...athleteResponse, birthYear: null}).birthYear,
    ).toBeNull();
  });

  it("accepte des statistiques absentes sans planter", () => {
    const athlete = parseAthlete({
      ...athleteResponse,
      lastStats: null,
      bestStats: null,
    });

    expect(athlete.lastStats).toBeNull();
    expect(athlete.bestStats).toBeNull();
  });

  it("normalise les chaînes vides en null", () => {
    const athlete = parseAthlete({...athleteResponse, currentClub: "   "});

    expect(athlete.currentClub).toBeNull();
  });

  it("signale explicitement un identifiant manquant", () => {
    expect(() => parseAthlete({...athleteResponse, id: undefined})).toThrow(
      ApiContractError,
    );
  });

  it("signale une divergence de type avec le chemin fautif", () => {
    expect(() =>
      parseAthlete({...athleteResponse, licenceId: "137264"}),
    ).toThrow(/athlete\.licenceId/);
  });
});

describe("parsePaginatedResult", () => {
  it("parse l'enveloppe réelle de l'API", () => {
    const page = parsePaginatedResult(
      competitionListResponse,
      parseCompetition,
    );

    expect(page.total).toBe(10148);
    expect(page.results).toHaveLength(1);
    expect(page.results[0]?.league).toBe("REUNION");
  });

  it("rejette une enveloppe sans tableau de résultats", () => {
    expect(() =>
      parsePaginatedResult(
        {...competitionListResponse, results: null},
        parseCompetition,
      ),
    ).toThrow(ApiContractError);
  });
});

describe("parseDetailedCompetition", () => {
  it("tolère une compétition sans détails", () => {
    const competition = parseDetailedCompetition({
      ...competitionListResponse.results[0],
      details: null,
    });

    expect(competition.details).toEqual([]);
  });

  it("parse les essais négatifs (échecs) sans les altérer", () => {
    const competition = parseDetailedCompetition({
      ...competitionListResponse.results[0],
      details: [
        {
          club: "CLUB HALTÉRO",
          countryCode: "FR",
          bodyWeight: 47.25,
          snatch1: 31,
          snatch2: 34,
          snatch3: -36,
          bestSnatch: 34,
          cj1: 42,
          cj2: 45,
          cj3: -48,
          bestCj: 45,
          total: 79,
          serie: "MONDE",
          category: "W50 F 48",
          iwf: 127.14,
          athlete: null,
        },
      ],
    });

    expect(competition.details[0]?.snatch3).toBe(-36);
    expect(competition.details[0]?.athlete).toBeNull();
  });
});

const season = {id: 9, name: "Saison 2025/2026"};
const nestedAthlete = {
  id: 1,
  licenceId: 137264,
  fullName: "Bastien BONNAMANT",
  birthYear: 1996,
  countryCode: "FR",
};

describe("parseAthleteResults", () => {
  it("lit les résultats avec saison, essais et rang", () => {
    const [first] = parseAthleteResults([
      {
        competitionId: 3,
        competitionName: "Coupe",
        league: "GE",
        date: "2025-11-15T00:00:00",
        season,
        club: "ASPTT STRASBOURG",
        category: "SEN M\u00a085",
        serie: "NAT",
        bodyWeight: 80.6,
        snatch1: 120,
        snatch2: -125,
        snatch3: 125,
        bestSnatch: 125,
        cj1: 160,
        cj2: 166,
        cj3: 0,
        bestCj: 166,
        total: 291,
        iwf: 339.1,
        rank: 1,
      },
    ]);

    expect(first?.season?.name).toBe("Saison 2025/2026");
    expect(first?.snatch2).toBe(-125);
    expect(first?.rank).toBe(1);
  });

  it("accepte un résultat sans saison ni rang", () => {
    const [first] = parseAthleteResults([
      {competitionId: 1, date: "2025-01-01T00:00:00", season: null, rank: null},
    ]);

    expect(first?.season).toBeNull();
    expect(first?.rank).toBeNull();
  });
});

describe("parseClub", () => {
  it("lit le club, ses saisons et ses athlètes", () => {
    const club = parseClub({
      name: "ASPTT STRASBOURG",
      season,
      seasons: [season],
      athletes: [
        {
          athlete: nestedAthlete,
          sex: "M",
          category: "SEN M 85",
          bestSnatch: 125,
          bestCj: 166,
          bestTotal: 291,
          bestIwf: 339.1,
          competitions: 2,
          success: {
            snatchMade: 4,
            snatchAttempted: 6,
            cjMade: 2,
            cjAttempted: 3,
          },
        },
      ],
      competitions: [
        {id: 3, name: "Coupe", date: "2025-11-15T00:00:00", athletes: 4},
      ],
    });

    expect(club.athletes[0]?.athlete.fullName).toBe("Bastien BONNAMANT");
    expect(club.athletes[0]?.success.snatchAttempted).toBe(6);
    expect(club.competitions[0]?.athletes).toBe(4);
  });

  it("refuse un club sans nom", () => {
    expect(() =>
      parseClub({
        name: "",
        season: null,
        seasons: [],
        athletes: [],
        competitions: [],
      }),
    ).toThrow(ApiContractError);
  });
});

describe("parseRanking", () => {
  const ranking = {
    season,
    seasons: [season],
    sex: "M",
    ageGroup: "SEN",
    sortBy: "total",
    categories: [
      {
        weight: "85",
        count: 12,
        rows: [
          {
            rank: 1,
            athlete: nestedAthlete,
            club: "HC",
            value: 300,
            competitionId: 3,
          },
        ],
      },
    ],
  };

  it("lit les catégories et leurs lignes", () => {
    const parsed = parseRanking(ranking);

    expect(parsed.categories[0]?.weight).toBe("85");
    expect(parsed.categories[0]?.rows[0]?.value).toBe(300);
  });

  it("refuse un tri inconnu", () => {
    expect(() => parseRanking({...ranking, sortBy: "points"})).toThrow(
      ApiContractError,
    );
  });
});

describe("parseSiteStats", () => {
  it("lit les compteurs, les saisons et les clubs", () => {
    const stats = parseSiteStats({
      competitions: 10148,
      athletes: 21340,
      clubs: 734,
      results: 186200,
      season,
      competitionsPerSeason: [{season, competitions: 418}],
      seasonSuccess: {
        snatchMade: 1,
        snatchAttempted: 2,
        cjMade: 0,
        cjAttempted: 0,
      },
      topClubs: [{name: "HC", score: 1842.6, athletes: 6}],
    });

    expect(stats.competitionsPerSeason[0]?.competitions).toBe(418);
    expect(stats.topClubs[0]?.score).toBe(1842.6);
  });
});

describe("sexe de l'athlète", () => {
  it("lit le sexe déduit des catégories", () => {
    expect(parseAthlete({...athleteResponse, sex: "M"}).sex).toBe("M");
  });
});

describe("liste d'athlètes", () => {
  it("lit un athlète de liste, avec son club et sans statistiques", () => {
    const page = parsePaginatedResult(
      {
        page: 1,
        resultsPerPage: 20,
        total: 1,
        results: [{...nestedAthlete, currentClub: "ASPTT STRASBOURG"}],
      },
      parseAthlete,
    );

    expect(page.results[0]?.currentClub).toBe("ASPTT STRASBOURG");
    expect(page.results[0]?.bestStats).toBeNull();
  });
});
