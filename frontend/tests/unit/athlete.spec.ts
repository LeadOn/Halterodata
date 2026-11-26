import {describe, expect, it} from "vitest";
import type {AthleteDto} from "~/lib/types/AthleteDto";
import {getAthleteStats} from "~/lib/utils/athlete";

const athlete: AthleteDto = {
  id: 1,
  licenceId: 137264,
  fullName: "Athlète",
  birthYear: null,
  countryCode: "FR",
  currentClub: null,
  sex: null,
  lastStats: null,
  bestStats: null,
};

describe("getAthleteStats", () => {
  // L'API peut renvoyer lastStats/bestStats à null.
  it("renvoie des statistiques vides plutôt que null", () => {
    const stats = getAthleteStats(athlete);

    expect(stats.best.total).toBeNull();
    expect(stats.last.snatch).toBeNull();
  });
});
