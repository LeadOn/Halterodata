import {getSortDirection, nextSort, toAriaSort} from "~/lib/utils/sort";
import type {SortDirection, SortState} from "~/lib/utils/sort";

/**
 * État de tri d'un tableau : colonne, sens, et ce qu'il faut pour l'en-tête
 * (`aria-sort`, sens affiché). Le tri reste local à la page, comme le filtre
 * de nom : il ne passe pas dans l'URL.
 *
 * `defaultSort` est l'ordre du tableau sans clic (`null` : l'ordre reçu).
 */
export function useTableSort<K extends string>(
  defaultSort: SortState<K> | null = null,
) {
  // Toujours réassigné en entier : une ref superficielle suffit.
  const sort = shallowRef<SortState<K> | null>(defaultSort);

  function toggle(key: K, initialDirection: SortDirection = "desc"): void {
    sort.value = nextSort(sort.value, key, initialDirection, defaultSort);
  }

  function directionOf(key: K): SortDirection | null {
    return getSortDirection(sort.value, key);
  }

  function ariaSort(key: K): "ascending" | "descending" | "none" {
    return toAriaSort(directionOf(key));
  }

  return {sort, toggle, directionOf, ariaSort};
}
