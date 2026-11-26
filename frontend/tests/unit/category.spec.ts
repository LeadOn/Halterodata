import {describe, expect, it} from "vitest";
import {
  formatCategory,
  formatSex,
  formatWeightClass,
  getAge,
  parseCategory,
} from "~/lib/utils/category";
import {formatSeason, formatSeasonShort} from "~/lib/utils/season";

describe("parseCategory", () => {
  // Scoresheet sépare le sexe et le poids par une espace insécable.
  it("découpe une catégorie Scoresheet", () => {
    expect(parseCategory("SEN M 85")).toEqual({
      ageGroup: "SEN",
      sex: "M",
      weight: "85",
    });
    expect(parseCategory("U15 F 49")?.sex).toBe("F");
    expect(parseCategory("SEN M >110")?.weight).toBe(">110");
  });

  it("refuse ce qui ne suit pas le motif", () => {
    expect(parseCategory(null)).toBeNull();
    expect(parseCategory("Senior -81")).toBeNull();
    expect(parseCategory("SEN X 85")).toBeNull();
  });
});

describe("mise en forme des catégories", () => {
  it("rend une catégorie lisible", () => {
    expect(formatCategory("SEN M 85")).toBe("Seniors · 85 kg");
    expect(formatCategory("U20 F 69")).toBe("U20 · 69 kg");
  });

  it("garde le texte brut d'une catégorie illisible", () => {
    expect(formatCategory("Open")).toBe("Open");
    expect(formatCategory(null)).toBe("—");
  });

  it("écrit les catégories ouvertes avec un plus", () => {
    expect(formatWeightClass(">110")).toBe("+110 kg");
    expect(formatWeightClass("+86")).toBe("+86 kg");
  });

  it("traduit le sexe", () => {
    expect(formatSex("M")).toBe("Homme");
    expect(formatSex("F")).toBe("Femme");
    expect(formatSex(null)).toBe("—");
  });
});

describe("getAge", () => {
  it("calcule l'âge à l'année près", () => {
    expect(getAge(1998, 2026)).toBe(28);
  });

  it("ne devine pas un âge inconnu ou impossible", () => {
    expect(getAge(null, 2026)).toBeNull();
    expect(getAge(2030, 2026)).toBeNull();
  });
});

describe("saisons", () => {
  it("abrège le nom Scoresheet", () => {
    expect(formatSeason("Saison 2025/2026")).toBe("2025–26");
    expect(formatSeasonShort("Saison 2025/2026")).toBe("25–26");
  });

  it("garde un nom qui ne suit pas le motif", () => {
    expect(formatSeason("Hors saison")).toBe("Hors saison");
  });
});
