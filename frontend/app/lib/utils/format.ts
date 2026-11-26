/**
 * Mise en forme des valeurs affichées : nombres, charges, valeur absente.
 *
 * Une valeur absente s'affiche toujours `PLACEHOLDER`, jamais `0` ni une
 * valeur inventée.
 */

export const PLACEHOLDER = "—";

const integerFormatter = new Intl.NumberFormat("fr-FR", {
  maximumFractionDigits: 0,
});

const decimalFormatter = new Intl.NumberFormat("fr-FR", {
  maximumFractionDigits: 2,
});

/** Entier avec séparateur de milliers français (« 10 148 »). */
export function formatInteger(value: number): string {
  return integerFormatter.format(value);
}

/**
 * Charge ou poids en kilogrammes (« 81,35 kg »).
 *
 * `null` et `0` signifient « pas de donnée » dans l'API : ils donnent le
 * tiret, pas « 0 kg ».
 */
export function formatKg(value: number | null): string {
  if (value === null || value <= 0) return PLACEHOLDER;
  return `${decimalFormatter.format(value)} kg`;
}

/**
 * Valeur numérique brute d'une cellule de résultat (meilleur essai, total,
 * points IWF). `null` et `0` donnent le tiret.
 */
export function formatScore(value: number | null): string {
  if (value === null || value <= 0) return PLACEHOLDER;
  return decimalFormatter.format(value);
}
