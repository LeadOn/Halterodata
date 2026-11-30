import {describe, expect, it} from "vitest";
import {
  compareSortValues,
  getSortDirection,
  nextSort,
  toAriaSort,
  positiveOrNull,
  sortRows,
} from "~/lib/utils/sort";

describe("compareSortValues", () => {
  it("trie les nombres dans les deux sens", () => {
    expect(compareSortValues(1, 2, "asc")).toBeLessThan(0);
    expect(compareSortValues(1, 2, "desc")).toBeGreaterThan(0);
  });

  it("trie le texte à la française, sans tenir compte des accents", () => {
    expect(compareSortValues("Émile", "Fabien", "asc")).toBeLessThan(0);
    expect(compareSortValues("élodie", "Elodie", "asc")).toBe(0);
  });

  it("laisse les valeurs absentes en fin de liste dans les deux sens", () => {
    expect(compareSortValues(null, 5, "asc")).toBeGreaterThan(0);
    expect(compareSortValues(null, 5, "desc")).toBeGreaterThan(0);
    expect(compareSortValues(null, null, "desc")).toBe(0);
  });
});

describe("sortRows", () => {
  const rows = [
    {id: 1, iwf: 300},
    {id: 2, iwf: null},
    {id: 3, iwf: 350},
    {id: 4, iwf: 300},
  ];

  it("trie une copie, de façon stable, valeurs absentes en dernier", () => {
    const sorted = sortRows(rows, (row) => row.iwf, "desc");
    expect(sorted.map(({id}) => id)).toEqual([3, 1, 4, 2]);
    expect(rows.map(({id}) => id)).toEqual([1, 2, 3, 4]);
  });
});

describe("positiveOrNull", () => {
  it("rend absentes les valeurs que le tableau affiche en tiret", () => {
    expect(positiveOrNull(0)).toBeNull();
    expect(positiveOrNull(-120)).toBeNull();
    expect(positiveOrNull(null)).toBeNull();
    expect(positiveOrNull(120)).toBe(120);
  });
});

describe("nextSort", () => {
  it("part dans le sens naturel, inverse, puis revient au défaut", () => {
    const first = nextSort(null, "iwf", "desc", null);
    expect(first).toEqual({key: "iwf", direction: "desc"});
    const second = nextSort(first, "iwf", "desc", null);
    expect(second).toEqual({key: "iwf", direction: "asc"});
    expect(nextSort(second, "iwf", "desc", null)).toBeNull();
  });

  it("repart du sens naturel en changeant de colonne", () => {
    expect(
      nextSort({key: "iwf", direction: "asc"}, "name", "asc", null),
    ).toEqual({key: "name", direction: "asc"});
  });

  it("alterne sur la colonne du tri par défaut", () => {
    const fallback = {key: "iwf", direction: "desc"} as const;
    const reversed = nextSort(fallback, "iwf", "desc", fallback);
    expect(reversed).toEqual({key: "iwf", direction: "asc"});
    expect(nextSort(reversed, "iwf", "desc", fallback)).toEqual(fallback);
  });
});

describe("en-tête de colonne", () => {
  it("donne le sens et l'aria-sort de la colonne triée seulement", () => {
    const sort = {key: "iwf", direction: "asc"} as const;
    expect(getSortDirection(sort, "iwf")).toBe("asc");
    expect(getSortDirection(sort, "total")).toBeNull();
    expect(toAriaSort("asc")).toBe("ascending");
    expect(toAriaSort("desc")).toBe("descending");
    expect(toAriaSort(null)).toBe("none");
  });
});
