/**
 * Libellés de saison. Scoresheet nomme les saisons « Saison 2025/2026 ».
 */

const YEARS = /(\d{4})\D+(\d{4})/;

/** « Saison 2025/2026 » → « 2025–26 », ou le nom tel quel s'il ne suit pas ce motif. */
export function formatSeason(name: string): string {
  const match = YEARS.exec(name);
  if (!match?.[1] || !match[2]) return name;
  return `${match[1]}–${match[2].slice(2)}`;
}

/** « Saison 2025/2026 » → « 25–26 », pour les axes des graphiques. */
export function formatSeasonShort(name: string): string {
  const match = YEARS.exec(name);
  if (!match?.[1] || !match[2]) return name;
  return `${match[1].slice(2)}–${match[2].slice(2)}`;
}
