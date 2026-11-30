import {describe, expect, it} from "vitest";
import {useTableSort} from "~/composables/useTableSort";

describe("useTableSort", () => {
  it("expose le sens et l'aria-sort de chaque colonne", () => {
    const {toggle, directionOf, ariaSort} = useTableSort<"iwf" | "name">();

    expect(ariaSort("iwf")).toBe("none");
    toggle("iwf");
    expect(directionOf("iwf")).toBe("desc");
    expect(ariaSort("iwf")).toBe("descending");
    expect(ariaSort("name")).toBe("none");
    toggle("name", "asc");
    expect(ariaSort("name")).toBe("ascending");
    expect(directionOf("iwf")).toBeNull();
  });

  it("revient au tri par défaut au troisième clic", () => {
    const {sort, toggle} = useTableSort<"iwf" | "total">({
      key: "iwf",
      direction: "desc",
    });

    toggle("total");
    toggle("total");
    toggle("total");
    expect(sort.value).toEqual({key: "iwf", direction: "desc"});
  });
});
