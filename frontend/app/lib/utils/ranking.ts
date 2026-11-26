/**
 * Classements : libellés des filtres et mise en forme des valeurs classées.
 */
import type {RankingSort} from "../types/Ranking";
import {formatKg, formatScore} from "./format";

export const RANKING_SORTS: readonly {value: RankingSort; label: string}[] = [
  {value: "total", label: "Total"},
  {value: "iwf", label: "IWF"},
  {value: "snatch", label: "Arraché"},
  {value: "cj", label: "Épaulé-jeté"},
];

/** Lit un tri venu de l'URL ; tout autre texte donne le total. */
export function parseRankingSort(value: unknown): RankingSort {
  return RANKING_SORTS.find((sort) => sort.value === value)?.value ?? "total";
}

/** Valeur classée : kilogrammes, ou points IWF sans unité. */
export function formatRankingValue(value: number, sortBy: RankingSort): string {
  return sortBy === "iwf" ? formatScore(value) : formatKg(value);
}
