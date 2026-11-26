<script setup lang="ts">
import {formatInteger} from "~/lib/utils/format";
import {getEndIndex, getVisiblePages} from "~/lib/utils/pagination";

const props = withDefaults(
  defineProps<{
    currentPage: number;
    pageSize: number;
    totalItems: number;
    totalPages: number;
    /** Nom de l'entité paginée, au pluriel (« compétitions », « résultats »). */
    itemLabel?: string;
  }>(),
  {itemLabel: "éléments"},
);

const emit = defineEmits<{"page-change": [page: number]}>();

const startIndex = computed(() =>
  props.totalItems === 0 ? 0 : (props.currentPage - 1) * props.pageSize + 1,
);

const endIndex = computed(() =>
  getEndIndex(props.currentPage, props.pageSize, props.totalItems),
);

const formattedRange = computed(() => ({
  start: formatInteger(startIndex.value),
  end: formatInteger(endIndex.value),
  total: formatInteger(props.totalItems),
}));

const visiblePages = computed(() =>
  getVisiblePages(props.currentPage, props.totalPages),
);

const isFirstPage = computed(() => props.currentPage <= 1);
const isLastPage = computed(() => props.currentPage >= props.totalPages);

function changePage(page: number): void {
  if (page <= 0 || page > props.totalPages) return;
  emit("page-change", page);
}

const ARROW_CLASS =
  "border-line-strong text-fg-strong hover:bg-sunken flex size-11 cursor-pointer items-center justify-center rounded-full border transition-colors duration-150 disabled:cursor-not-allowed disabled:opacity-40";
</script>

<template>
  <nav
    class="flex flex-col gap-3 py-4 sm:flex-row sm:items-center sm:justify-between"
    aria-label="Pagination">
    <p class="text-fg-muted text-center text-sm sm:text-left">
      Affichage de
      <span class="font-condensed text-fg-strong text-base font-bold">{{
        formattedRange.start
      }}</span>
      à
      <span class="font-condensed text-fg-strong text-base font-bold">{{
        formattedRange.end
      }}</span>
      sur
      <span class="font-condensed text-fg-strong text-base font-bold">{{
        formattedRange.total
      }}</span>
      {{ itemLabel }}
    </p>

    <div class="flex items-center justify-center gap-1">
      <button
        type="button"
        :class="ARROW_CLASS"
        :disabled="isFirstPage"
        aria-label="Page précédente"
        @click="changePage(currentPage - 1)">
        <UiIcon name="chevron-left" />
      </button>

      <template v-for="(item, index) in visiblePages" :key="`${item}-${index}`">
        <span
          v-if="item === 'ellipsis'"
          class="text-fg-muted w-6 text-center"
          aria-hidden="true">
          …
        </span>
        <button
          v-else
          type="button"
          :class="[
            'font-condensed h-11 min-w-11 cursor-pointer rounded-full px-2 text-base font-bold tabular-nums transition-colors duration-150',
            item === currentPage
              ? 'bg-primary text-on-primary'
              : 'text-fg-strong hover:bg-sunken',
          ]"
          :aria-label="`Page ${item}`"
          :aria-current="item === currentPage ? 'page' : undefined"
          @click="changePage(item)">
          {{ item }}
        </button>
      </template>

      <button
        type="button"
        :class="ARROW_CLASS"
        :disabled="isLastPage"
        aria-label="Page suivante"
        @click="changePage(currentPage + 1)">
        <UiIcon name="chevron-right" />
      </button>
    </div>
  </nav>
</template>
