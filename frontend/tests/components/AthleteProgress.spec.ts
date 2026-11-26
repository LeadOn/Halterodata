import {mountSuspended} from "@nuxt/test-utils/runtime";
import {describe, expect, it} from "vitest";
import Progress from "~/components/Athlete/Progress.vue";
import type {AthleteResultDto} from "~/lib/types/AthleteResult";

function result(
  competitionId: number,
  season: {id: number; name: string},
  total: number,
): AthleteResultDto {
  return {
    competitionId,
    competitionName: "Coupe",
    league: "GE",
    date: `20${season.id}-01-01T00:00:00`,
    season,
    club: null,
    category: "SEN M 85",
    serie: null,
    bodyWeight: 80,
    snatch1: null,
    snatch2: null,
    snatch3: null,
    bestSnatch: 120,
    cj1: null,
    cj2: null,
    cj3: null,
    bestCj: total - 120,
    total,
    iwf: null,
    rank: null,
  };
}

const results = [
  result(2, {id: 25, name: "2025/2026"}, 293),
  result(1, {id: 24, name: "2024/2025"}, 280),
];

describe("AthleteProgress", () => {
  it("affiche la valeur d'une saison au survol et la masque en sortant", async () => {
    const component = await mountSuspended(Progress, {props: {results}});
    const zones = component.findAll("rect[tabindex='0']");

    expect(zones).toHaveLength(2);
    expect(zones[1]?.attributes("aria-label")).toBe("Saison 2025–26 : 293 kg");

    await zones[1]?.trigger("pointerenter");
    expect(component.text()).toContain("Saison 2025–26");
    expect(component.text()).toContain("1 compétition(s)");

    await zones[1]?.trigger("pointerleave");
    expect(component.text()).not.toContain("Saison 2025–26");
  });

  it("affiche aussi la valeur au focus clavier", async () => {
    const component = await mountSuspended(Progress, {props: {results}});

    await component.findAll("rect[tabindex='0']")[0]?.trigger("focus");

    expect(component.text()).toContain("280 kg");
  });
});
