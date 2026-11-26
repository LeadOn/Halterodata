import type {ComputedRef, Ref, WatchSource} from "vue";
import type {SearchParams} from "~/lib/api/config";
import type {PaginatedResult} from "~/lib/types/PaginatedResult";
import {getTotalPages} from "~/lib/utils/pagination";

export interface UsePaginatedSearchOptions<T> {
  /** Clé `useAsyncData`. Fonction si elle dépend d'une source réactive. */
  key: string | (() => string);
  /** Appel API à exécuter, toujours une fonction de `lib/api/`. */
  fetcher: (params: SearchParams) => Promise<PaginatedResult<T>>;
  /** Sources réactives supplémentaires déclenchant un rechargement. */
  watchSources?: WatchSource[];
  pageSize?: number;
}

export interface UsePaginatedSearch<T> {
  items: ComputedRef<T[]>;
  totalItems: ComputedRef<number>;
  totalPages: ComputedRef<number>;
  currentPage: Ref<number>;
  pageSize: Ref<number>;
  /** Champ de saisie, lié en `v-model`. */
  searchTerm: Ref<string>;
  loading: ComputedRef<boolean>;
  error: Ref<Error | undefined>;
  /** Valide la saisie courante et relance la recherche en première page. */
  search: () => void;
  clearSearch: () => void;
  setPageSize: (size: number) => void;
  changePage: (page: number) => void;
  refresh: () => Promise<void>;
}

/**
 * Recherche paginée sur une liste de l'API (compétitions, clubs).
 *
 * Mutualise la pagination, la recherche et le chargement SSR.
 */
export async function usePaginatedSearch<T>(
  options: UsePaginatedSearchOptions<T>,
): Promise<UsePaginatedSearch<T>> {
  const currentPage = ref(1);
  const pageSize = ref(options.pageSize ?? 20);
  const searchTerm = ref("");
  /**
   * Terme réellement envoyé à l'API. Distinct de `searchTerm` pour que la
   * frappe au clavier ne déclenche pas un appel réseau par caractère.
   */
  const submittedSearch = ref("");

  const {data, status, error, refresh} = await useAsyncData(
    options.key,
    () =>
      options.fetcher({
        page: currentPage.value,
        size: pageSize.value,
        keywords: submittedSearch.value,
      }),
    {
      watch: [
        currentPage,
        pageSize,
        submittedSearch,
        ...(options.watchSources ?? []),
      ],
    },
  );

  const items = computed<T[]>(() => data.value?.results ?? []);
  const totalItems = computed(() => data.value?.total ?? 0);
  const totalPages = computed(() =>
    getTotalPages(
      totalItems.value,
      data.value?.resultsPerPage ?? pageSize.value,
    ),
  );
  const loading = computed(() => status.value === "pending");

  function search(): void {
    currentPage.value = 1;
    submittedSearch.value = searchTerm.value;
  }

  function clearSearch(): void {
    searchTerm.value = "";
    search();
  }

  function setPageSize(size: number): void {
    pageSize.value = Number(size);
    currentPage.value = 1;
  }

  function changePage(page: number): void {
    if (page <= 0 || page > totalPages.value) return;
    currentPage.value = page;
  }

  return {
    items,
    totalItems,
    totalPages,
    currentPage,
    pageSize,
    searchTerm,
    loading,
    error,
    search,
    clearSearch,
    setPageSize,
    changePage,
    refresh: async () => {
      await refresh();
    },
  };
}
