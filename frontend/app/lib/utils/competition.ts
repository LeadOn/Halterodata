/**
 * Mise en forme des données de compétition : libellés d'énumérations, variantes
 * de badge, dates et essais.
 *
 * Partagées par la page d'accueil, `Competition/List.vue` et la page
 * compétition — ne pas réécrire ces mappings dans un template.
 */
import type {BadgeVariant} from "../types/Badge";
import {CompetitionGender, CompetitionState} from "../types/Competition";
import {PLACEHOLDER} from "./format";

/** Date de l'API lue en heure locale, ou `null` si absente ou invalide. */
function parseDate(date: string | null): Date | null {
  if (!date) return null;
  const parsed = new Date(date);
  return Number.isNaN(parsed.getTime()) ? null : parsed;
}

/** Date d'une compétition au format court français (« 22/11/2026 »). */
export function formatCompetitionDate(date: string | null): string {
  const parsed = parseDate(date);
  if (!parsed) return PLACEHOLDER;
  return new Intl.DateTimeFormat("fr-FR", {dateStyle: "short"}).format(parsed);
}

/** Date d'une compétition en toutes lettres (« 22 novembre 2026 »). */
export function formatLongDate(date: string | null): string {
  const parsed = parseDate(date);
  if (!parsed) return PLACEHOLDER;
  return new Intl.DateTimeFormat("fr-FR", {dateStyle: "long"}).format(parsed);
}

/** Morceaux d'une date pour les tuiles de date (« 22 », « nov. », « 2026 »). */
export function getDateParts(
  date: string | null,
): {day: string; month: string; year: string} | null {
  const parsed = parseDate(date);
  if (!parsed) return null;
  const format = (options: Intl.DateTimeFormatOptions): string =>
    new Intl.DateTimeFormat("fr-FR", options).format(parsed);
  return {
    day: format({day: "numeric"}),
    month: format({month: "short"}),
    year: format({year: "numeric"}),
  };
}

export function getStatusLabel(state: number): string {
  switch (state) {
    case CompetitionState.Finished:
      return "Terminée";
    case CompetitionState.InProgress:
      return "En cours";
    default:
      return "Inconnu";
  }
}

/** Vrai pour une compétition en cours, signalée par un badge animé. */
export function isInProgress(state: number): boolean {
  return state === CompetitionState.InProgress;
}

/**
 * Variante de badge correspondant à l'état d'une compétition.
 *
 * Presque toutes les compétitions sont terminées : seul l'état « en cours »
 * ressort, pour ne pas colorer toute la liste.
 */
export function getStatusVariant(state: number): BadgeVariant {
  switch (state) {
    case CompetitionState.Finished:
      return "neutral";
    case CompetitionState.InProgress:
      return "primary";
    default:
      return "outline";
  }
}

export function getGenderLabel(gender: number): string {
  switch (gender) {
    case CompetitionGender.Male:
      return "Masculin";
    case CompetitionGender.Female:
      return "Féminin";
    case CompetitionGender.Mixed:
      return "Mixte";
    default:
      return "N/A";
  }
}

export function getTypeLabel(type: boolean): string {
  return type ? "En équipe" : "Individuelle";
}

/**
 * Classe d'affichage d'un essai.
 *
 * Convention Scoresheet : positif = réussi, négatif = manqué, 0/null = non
 * tenté. Un essai manqué est aussi barré : la couleur ne porte jamais seule
 * l'information.
 */
export function getAttemptClass(value: number | null): string {
  if (value === null || value === 0) return "text-fg-muted";
  return value > 0 ? "text-success" : "text-danger line-through";
}

/** Libellé d'un essai : les échecs sont affichés entre parenthèses. */
export function getAttemptDisplay(value: number | null): string {
  if (value === null || value === 0) return PLACEHOLDER;
  if (value < 0) return `(${Math.abs(value)})`;
  return String(value);
}

/**
 * Borne un titre de page pour le SEO.
 *
 * Les moteurs tronquent autour de 60 caractères, et certains noms de
 * compétition renvoyés par l'API dépassent 130 caractères (le nom y est
 * parfois dupliqué). On coupe sur une limite de mot.
 */
export function truncateForTitle(text: string, maxLength = 60): string {
  if (text.length <= maxLength) return text;

  const cut = text.slice(0, maxLength);
  const lastSpace = cut.lastIndexOf(" ");
  const base = lastSpace > maxLength / 2 ? cut.slice(0, lastSpace) : cut;

  return `${base.trimEnd()}…`;
}
