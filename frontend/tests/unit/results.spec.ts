import {describe, expect, it} from "vitest";
import type {CompetitionDetail} from "~/lib/types/CompetitionDetail";
import {
  countResults,
  getGroupKey,
  getMedal,
  groupRankedDetails,
  rankDetails,
} from "~/lib/utils/results";

function buildDetail(
  name: string,
  overrides: Partial<CompetitionDetail> = {},
): CompetitionDetail {
  return {
    club: "ASPTT STRASBOURG",
    countryCode: "FR",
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
    serie: "A",
    category: "SEN M 81",
    iwf: null,
    athlete: {
      id: name.length,
      licenceId: 137264,
      fullName: name,
      birthYear: null,
      countryCode: "FR",
      currentClub: null,
      sex: null,
      lastStats: null,
      bestStats: null,
    },
    ...overrides,
  };
}

const names = (list: {detail: CompetitionDetail}[]): (string | null)[] =>
  list.map((entry) => entry.detail.athlete?.fullName ?? null);

describe("getGroupKey", () => {
  it("assemble catégorie et série, ou « Général » sans l'une ni l'autre", () => {
    expect(getGroupKey(buildDetail("A"))).toBe("SEN M 81 – A");
    expect(getGroupKey(buildDetail("A", {category: null, serie: null}))).toBe(
      "Général",
    );
  });
});

describe("rankDetails", () => {
  it("classe par total décroissant dans chaque groupe, groupes dans l'ordre de l'API", () => {
    const ranked = rankDetails([
      buildDetail("Moyen", {total: 250}),
      buildDetail("Autre", {category: "SEN M 73", total: 200}),
      buildDetail("Fort", {total: 300}),
    ]);

    expect(names(ranked)).toEqual(["Fort", "Moyen", "Autre"]);
    expect(ranked.map((entry) => entry.rank)).toEqual([1, 2, 1]);
  });

  it("fait partager le rang aux totaux égaux", () => {
    const ranked = rankDetails([
      buildDetail("A", {total: 300}),
      buildDetail("B", {total: 280}),
      buildDetail("C", {total: 280}),
      buildDetail("D", {total: 250}),
    ]);

    expect(ranked.map((entry) => entry.rank)).toEqual([1, 2, 2, 4]);
  });

  it("ne classe pas un athlète sans total et le place en fin de groupe", () => {
    const ranked = rankDetails([
      buildDetail("Sans total", {total: 0}),
      buildDetail("Classé", {total: 200}),
      buildDetail("Absent", {total: null}),
    ]);

    expect(names(ranked)).toEqual(["Classé", "Sans total", "Absent"]);
    expect(ranked.map((entry) => entry.rank)).toEqual([1, null, null]);
  });
});

describe("groupRankedDetails", () => {
  it("regroupe en gardant l'ordre de la liste", () => {
    const groups = groupRankedDetails(
      rankDetails([
        buildDetail("A", {total: 200}),
        buildDetail("B", {category: "SEN M 73", total: 210}),
      ]),
    );

    expect(groups.map(([key]) => key)).toEqual([
      "SEN M 81 – A",
      "SEN M 73 – A",
    ]);
  });
});

describe("getMedal", () => {
  it("donne or, argent et bronze au podium seulement", () => {
    expect([1, 2, 3, 4, null].map(getMedal)).toEqual([
      "gold",
      "silver",
      "bronze",
      null,
      null,
    ]);
  });
});

describe("countResults", () => {
  it("compte participants, catégories et clubs distincts", () => {
    expect(
      countResults([
        buildDetail("A"),
        buildDetail("B", {club: "AS MULHOUSE"}),
        buildDetail("C", {category: "SEN M 73", club: null}),
      ]),
    ).toEqual({participants: 3, groups: 2, clubs: 2});
  });
});
