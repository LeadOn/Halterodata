import {describe, expect, it} from "vitest";
import {
  formatCompetitionDate,
  formatLongDate,
  getDateParts,
  getAttemptClass,
  getAttemptDisplay,
  getGenderLabel,
  getStatusLabel,
  getStatusVariant,
  getTypeLabel,
  isInProgress,
  truncateForTitle,
} from "~/lib/utils/competition";

describe("getAttemptDisplay", () => {
  // Convention Scoresheet : positif = réussi, négatif = manqué, 0/null = non tenté.
  it("affiche un essai réussi tel quel", () => {
    expect(getAttemptDisplay(121)).toBe("121");
  });

  it("affiche un essai manqué entre parenthèses, en valeur absolue", () => {
    expect(getAttemptDisplay(-36)).toBe("(36)");
  });

  it("affiche un tiret pour un essai non tenté", () => {
    expect(getAttemptDisplay(0)).toBe("—");
    expect(getAttemptDisplay(null)).toBe("—");
  });
});

describe("getAttemptClass", () => {
  it("distingue réussite, échec et essai non tenté", () => {
    expect(getAttemptClass(121)).toContain("success");
    expect(getAttemptClass(-36)).toContain("danger");
    // Un échec est aussi barré : la couleur ne porte pas seule l'information.
    expect(getAttemptClass(-36)).toContain("line-through");
    expect(getAttemptClass(null)).toContain("fg-muted");
    expect(getAttemptClass(0)).toContain("fg-muted");
  });
});

describe("formatage des dates", () => {
  it("formate une date de compétition au format court", () => {
    expect(formatCompetitionDate("2026-08-08T00:00:00")).toBe("08/08/2026");
  });

  it("formate une date en toutes lettres", () => {
    expect(formatLongDate("2026-08-08T00:00:00")).toBe("8 août 2026");
  });

  it("découpe une date pour les tuiles", () => {
    expect(getDateParts("2026-11-22T00:00:00")).toEqual({
      day: "22",
      month: "nov.",
      year: "2026",
    });
    expect(getDateParts(null)).toBeNull();
  });

  it("rend un tiret quand la date est absente ou invalide", () => {
    expect(formatCompetitionDate(null)).toBe("—");
    expect(formatLongDate("pas une date")).toBe("—");
  });
});

describe("libellés", () => {
  it("traduit les états de compétition", () => {
    expect(getStatusLabel(0)).toBe("En cours");
    expect(getStatusLabel(1)).toBe("Terminée");
    expect(getStatusLabel(42)).toBe("Inconnu");
  });

  it("traduit les genres", () => {
    expect(getGenderLabel(0)).toBe("Masculin");
    expect(getGenderLabel(1)).toBe("Féminin");
    expect(getGenderLabel(2)).toBe("Mixte");
    expect(getGenderLabel(9)).toBe("N/A");
  });

  it("traduit le type de compétition", () => {
    expect(getTypeLabel(true)).toBe("En équipe");
    expect(getTypeLabel(false)).toBe("Individuelle");
  });
});

describe("état de compétition", () => {
  it("ne fait ressortir que l'état « en cours »", () => {
    expect(getStatusVariant(0)).toBe("primary");
    expect(getStatusVariant(1)).toBe("neutral");
    expect(getStatusVariant(42)).toBe("outline");
  });

  it("détecte une compétition en cours", () => {
    expect(isInProgress(0)).toBe(true);
    expect(isInProgress(1)).toBe(false);
  });
});

describe("truncateForTitle", () => {
  it("laisse un titre court intact", () => {
    expect(truncateForTitle("Championnat de Bretagne")).toBe(
      "Championnat de Bretagne",
    );
  });

  it("coupe sur une limite de mot et ajoute une ellipse", () => {
    const long =
      "HDF - Championnats d'Europe Masters - Waregem - HDF - Championnats d'Europe Masters - Waregem - Femmes";
    const result = truncateForTitle(long);

    expect(result.length).toBeLessThanOrEqual(61);
    expect(result.endsWith("…")).toBe(true);
    expect(result).not.toContain("  ");
  });

  it("coupe brutalement quand le premier mot dépasse déjà la limite", () => {
    const result = truncateForTitle("A".repeat(100), 20);

    expect(result).toBe(`${"A".repeat(20)}…`);
  });
});
