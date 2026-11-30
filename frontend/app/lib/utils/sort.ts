/**
 * Tri des tableaux, côté client.
 *
 * Réservé aux tableaux dont l'API renvoie toutes les lignes en une réponse
 * (résultats d'une compétition, athlètes d'un club, résultats d'un
 * athlète) : trier une page d'une liste paginée par l'API ne trierait que
 * cette page.
 */

export type SortDirection = "asc" | "desc";

/** Colonne triée et sens du tri. */
export interface SortState<K extends string> {
  key: K;
  direction: SortDirection;
}

/** Valeur de tri d'une cellule. `null` : valeur absente, toujours en fin. */
export type SortValue = number | string | null;

const collator = new Intl.Collator("fr-FR", {
  sensitivity: "base",
  numeric: true,
});

/**
 * Compare deux valeurs dans le sens demandé. Une valeur absente passe en fin
 * de liste dans les deux sens : un « — » ne doit jamais remonter en tête.
 */
export function compareSortValues(
  a: SortValue,
  b: SortValue,
  direction: SortDirection,
): number {
  if (a === null || b === null) {
    if (a === b) return 0;
    return a === null ? 1 : -1;
  }
  const order =
    typeof a === "number" && typeof b === "number"
      ? a - b
      : collator.compare(String(a), String(b));
  return direction === "asc" ? order : -order;
}

/** Copie triée de `items`. Tri stable : à égalité, l'ordre reçu est gardé. */
export function sortRows<T>(
  items: readonly T[],
  getValue: (item: T) => SortValue,
  direction: SortDirection,
): T[] {
  return [...items].sort((a, b) =>
    compareSortValues(getValue(a), getValue(b), direction),
  );
}

/**
 * Valeur numérique triable : `null`, `0` et les valeurs négatives (pas de
 * total, pas pesé) deviennent absentes, comme le tiret affiché.
 */
export function positiveOrNull(value: number | null): number | null {
  return value !== null && value > 0 ? value : null;
}

/**
 * Tri suivant après un clic sur la colonne `key`. Une nouvelle colonne part
 * dans son sens naturel (`initialDirection`) ; un deuxième clic l'inverse ;
 * un troisième revient au tri par défaut du tableau (`fallback`).
 */
export function nextSort<K extends string>(
  current: SortState<K> | null,
  key: K,
  initialDirection: SortDirection,
  fallback: SortState<K> | null,
): SortState<K> | null {
  if (current?.key !== key) return {key, direction: initialDirection};
  if (current.direction === initialDirection) {
    return {key, direction: initialDirection === "asc" ? "desc" : "asc"};
  }
  // Retour au défaut, sauf s'il désigne déjà cette colonne dans ce sens.
  return fallback?.key === key && fallback.direction === current.direction
    ? {key, direction: initialDirection}
    : fallback;
}

/** Sens du tri sur la colonne `key`, ou `null` si elle n'est pas triée. */
export function getSortDirection<K extends string>(
  sort: SortState<K> | null,
  key: K,
): SortDirection | null {
  return sort?.key === key ? sort.direction : null;
}

/** Valeur d'`aria-sort` d'un en-tête de colonne. */
export function toAriaSort(
  direction: SortDirection | null,
): "ascending" | "descending" | "none" {
  if (direction === null) return "none";
  return direction === "asc" ? "ascending" : "descending";
}
