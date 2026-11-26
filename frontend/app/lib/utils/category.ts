/**
 * Lecture des catégories écrites par Scoresheet : catégorie d'âge, sexe et
 * catégorie de poids (« SEN M 85 », « U15 F 49 »). Scoresheet sépare le sexe
 * et le poids par une espace insécable.
 *
 * Les catégories de poids changent d'une saison à l'autre : toujours lire
 * celle du résultat, jamais une liste fixe.
 */
import {PLACEHOLDER} from "./format";

export interface CategoryParts {
  ageGroup: string;
  sex: "M" | "F";
  /** Catégorie de poids telle qu'écrite (« 85 », « >110 »). */
  weight: string;
}

const AGE_GROUP_LABELS: Record<string, string> = {SEN: "Seniors"};

/** Découpe une catégorie, ou `null` si elle ne suit pas le motif. */
export function parseCategory(category: string | null): CategoryParts | null {
  if (!category) return null;
  // `\s` couvre l'espace insécable.
  const tokens = category.trim().split(/\s+/);
  if (tokens.length < 3) return null;
  const sex = tokens.at(-2);
  const weight = tokens.at(-1);
  if ((sex !== "M" && sex !== "F") || !weight) return null;
  return {ageGroup: tokens.slice(0, -2).join(" "), sex, weight};
}

/** Catégorie de poids lisible : « 85 kg », « +110 kg ». */
export function formatWeightClass(weight: string): string {
  const open = weight.startsWith(">") || weight.startsWith("+");
  return `${open ? "+" : ""}${open ? weight.slice(1) : weight} kg`;
}

/** Catégorie d'âge lisible : « Seniors », sinon telle qu'écrite (« U20 »). */
export function formatAgeGroup(ageGroup: string): string {
  return AGE_GROUP_LABELS[ageGroup] ?? ageGroup;
}

/** Catégorie lisible : « Seniors · 85 kg », ou le texte brut si illisible. */
export function formatCategory(category: string | null): string {
  const parts = parseCategory(category);
  if (!parts) return category ?? PLACEHOLDER;
  return `${formatAgeGroup(parts.ageGroup)} · ${formatWeightClass(parts.weight)}`;
}

/** Sexe lisible : « Homme », « Femme », ou le tiret. */
export function formatSex(sex: string | null): string {
  if (sex === "M") return "Homme";
  if (sex === "F") return "Femme";
  return PLACEHOLDER;
}

/**
 * Âge à l'année près : Scoresheet ne donne que l'année de naissance.
 * `null` sans année connue.
 */
export function getAge(
  birthYear: number | null,
  currentYear: number,
): number | null {
  if (birthYear === null || birthYear <= 0 || birthYear > currentYear) {
    return null;
  }
  return currentYear - birthYear;
}
