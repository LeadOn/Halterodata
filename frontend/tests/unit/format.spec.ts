import {describe, expect, it} from "vitest";
import {formatInteger, formatKg, formatScore} from "~/lib/utils/format";

/** `Intl` sépare les milliers par une espace fine insécable. */
function normalizeSpaces(text: string): string {
  return text.replace(/\s/g, " ");
}

describe("formatInteger", () => {
  it("sépare les milliers à la française", () => {
    expect(normalizeSpaces(formatInteger(10148))).toBe("10 148");
    expect(formatInteger(42)).toBe("42");
  });
});

describe("formatKg", () => {
  it("affiche la charge en kilogrammes, virgule décimale", () => {
    expect(formatKg(135)).toBe("135 kg");
    expect(formatKg(81.35)).toBe("81,35 kg");
  });

  it("rend un tiret pour une valeur absente, jamais « 0 kg »", () => {
    expect(formatKg(null)).toBe("—");
    expect(formatKg(0)).toBe("—");
  });
});

describe("formatScore", () => {
  it("affiche la valeur brute", () => {
    expect(formatScore(300)).toBe("300");
    expect(formatScore(312.5)).toBe("312,5");
  });

  it("rend un tiret pour une valeur absente", () => {
    expect(formatScore(null)).toBe("—");
    expect(formatScore(0)).toBe("—");
    expect(formatScore(-36)).toBe("—");
  });
});
