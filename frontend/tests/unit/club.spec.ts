import {describe, expect, it} from "vitest";
import type {ClubAthleteDto} from "~/lib/types/Club";
import {splitFullName} from "~/lib/utils/athlete";
import {getClubLink, rankClubAthletes} from "~/lib/utils/club";
import {formatRankingValue, parseRankingSort} from "~/lib/utils/ranking";

function entry(id: number, bestIwf: number | null): ClubAthleteDto {
  return {
    athlete: {
      id,
      licenceId: id,
      fullName: `Athlète ${id}`,
      birthYear: null,
      countryCode: "FR",
      currentClub: null,
      sex: null,
      lastStats: null,
      bestStats: null,
    },
    sex: "M",
    category: null,
    bestSnatch: null,
    bestCj: null,
    bestTotal: null,
    bestIwf,
    competitions: 1,
    success: {snatchMade: 0, snatchAttempted: 0, cjMade: 0, cjAttempted: 0},
  };
}

describe("rankClubAthletes", () => {
  it("partage le rang à égalité et ne classe pas sans IWF", () => {
    const ranked = rankClubAthletes([
      entry(1, 340),
      entry(2, 300),
      entry(3, 300),
      entry(4, 250),
      entry(5, null),
    ]);

    expect(ranked.map(({rank}) => rank)).toEqual([1, 2, 2, 4, null]);
  });
});

describe("getClubLink", () => {
  it("encode le nom du club", () => {
    expect(getClubLink("ASPTT STRASBOURG")).toBe("/club/ASPTT%20STRASBOURG");
    expect(getClubLink("A/B")).toBe("/club/A%2FB");
  });
});

describe("splitFullName", () => {
  it("sépare le prénom du nom écrit en capitales", () => {
    expect(splitFullName("Bastien BONNAMANT")).toEqual({
      firstName: "Bastien",
      lastName: "BONNAMANT",
    });
    expect(splitFullName("Marie helene BONNAMANT").firstName).toBe(
      "Marie helene",
    );
  });

  it("garde tout en prénom sans nom en capitales", () => {
    expect(splitFullName("Athlète")).toEqual({
      firstName: "Athlète",
      lastName: "",
    });
  });
});

describe("classements", () => {
  it("lit le tri de l'URL, le total par défaut", () => {
    expect(parseRankingSort("iwf")).toBe("iwf");
    expect(parseRankingSort("points")).toBe("total");
    expect(parseRankingSort(undefined)).toBe("total");
  });

  it("met la valeur classée en forme", () => {
    expect(formatRankingValue(300, "total")).toBe("300 kg");
    expect(formatRankingValue(348.2, "iwf")).toBe("348,2");
  });
});
