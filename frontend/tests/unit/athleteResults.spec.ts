import {describe, expect, it} from "vitest";
import type {AthleteResultDto} from "~/lib/types/AthleteResult";
import {
  compareSeasonToRecords,
  formatLift,
  getBest,
  getSeasonBests,
  getSeasons,
  getSuccessRates,
  toPercent,
} from "~/lib/utils/athleteResults";

const older = {id: 8, name: "Saison 2024/2025"};
const newer = {id: 9, name: "Saison 2025/2026"};

function result(overrides: Partial<AthleteResultDto>): AthleteResultDto {
  return {
    competitionId: 1,
    competitionName: "Coupe",
    league: "GE",
    date: "2025-01-01T00:00:00",
    season: older,
    club: "ASPTT STRASBOURG",
    category: "SEN M 85",
    serie: "NAT",
    bodyWeight: 80,
    snatch1: null,
    snatch2: null,
    snatch3: null,
    bestSnatch: null,
    cj1: null,
    cj2: null,
    cj3: null,
    bestCj: null,
    total: null,
    iwf: null,
    rank: null,
    ...overrides,
  };
}

// Du plus récent au plus ancien, comme l'API.
const results = [
  result({
    competitionId: 3,
    date: "2025-11-15T00:00:00",
    season: newer,
    bestSnatch: 125,
    bestCj: 166,
    total: 291,
    iwf: 339.1,
    snatch1: 120,
    snatch2: -125,
    snatch3: 125,
    cj1: 160,
    cj2: 166,
    cj3: 0,
  }),
  result({
    competitionId: 2,
    date: "2025-03-01T00:00:00",
    bestSnatch: 135,
    bestCj: 165,
    total: 300,
    iwf: 348.2,
    snatch1: -130,
    snatch2: 130,
    snatch3: 135,
  }),
  result({competitionId: 1, date: "2024-10-01T00:00:00", total: 300}),
];

describe("getBest", () => {
  it("garde la meilleure valeur, la plus ancienne à égalité", () => {
    const best = getBest(results, "total");

    expect(best?.value).toBe(300);
    expect(best?.result.competitionId).toBe(1);
  });

  it("ignore les valeurs nulles", () => {
    expect(getBest([result({})], "snatch")).toBeNull();
  });
});

describe("saisons", () => {
  it("liste les saisons de la plus récente à la plus ancienne", () => {
    expect(getSeasons(results).map(({id}) => id)).toEqual([9, 8]);
  });

  it("donne les meilleurs de chaque saison, de la plus ancienne à la plus récente", () => {
    const bests = getSeasonBests(results);

    expect(bests.map(({season}) => season.id)).toEqual([8, 9]);
    expect(bests[0]?.bests.snatch).toBe(135);
    expect(bests[0]?.competitions).toBe(2);
    expect(bests[1]?.bests.total).toBe(291);
  });
});

describe("compareSeasonToRecords", () => {
  it("compare la saison au record et repère un record battu", () => {
    const rows = compareSeasonToRecords(results, newer.id);
    const snatch = rows.find(({lift}) => lift.key === "snatch");
    const cj = rows.find(({lift}) => lift.key === "cj");

    expect(snatch?.isRecord).toBe(false);
    expect(snatch?.percent).toBe(93);
    expect(cj?.isRecord).toBe(true);
    expect(cj?.record?.value).toBe(166);
  });
});

describe("getSuccessRates", () => {
  it("compte les essais réussis et tentés, sans les non tentés", () => {
    const rates = getSuccessRates(results);

    expect(rates.snatch).toEqual({made: 4, attempted: 6});
    expect(rates.cj).toEqual({made: 2, attempted: 2});
    expect(rates.byAttempt[2]?.cj).toEqual({made: 0, attempted: 0});
  });

  it("ne donne pas de taux sans essai tenté", () => {
    expect(toPercent({made: 0, attempted: 0})).toBeNull();
    expect(toPercent({made: 2, attempted: 3})).toBe(67);
  });
});

describe("formatLift", () => {
  it("met les kilos et les points en forme", () => {
    expect(formatLift(135, "snatch")).toBe("135 kg");
    expect(formatLift(348.2, "iwf")).toBe("348,2");
    expect(formatLift(null, "total")).toBe("—");
  });
});
