<script setup lang="ts">
import type {CompetitionDto} from "~/lib/types/Competition";
import {
  getGenderLabel,
  getTypeLabel,
  isInProgress,
} from "~/lib/utils/competition";
import {PLACEHOLDER} from "~/lib/utils/format";

/**
 * Compétitions en lignes, groupées par mois. Seul l'état « en cours » est en
 * rouge : presque toutes sont terminées, la liste ne doit pas rougir.
 */
withDefaults(
  defineProps<{
    competitions?: CompetitionDto[];
    loading?: boolean;
    currentPage?: number;
    pageSize?: number;
    totalItems?: number;
    totalPages?: number;
  }>(),
  {
    competitions: () => [],
    loading: false,
    currentPage: 1,
    pageSize: 20,
    totalItems: 0,
    totalPages: 0,
  },
);

defineEmits<{"page-change": [page: number]}>();

function getLink(competition: CompetitionDto): string {
  return `/competition/${competition.id}`;
}

function getMeta(competition: CompetitionDto): string {
  return [
    competition.league || PLACEHOLDER,
    getGenderLabel(competition.gender),
    getTypeLabel(competition.type),
  ].join(" · ");
}
</script>

<template>
  <div>
    <UiCard v-if="loading" :padded="false">
      <UiLoadingState label="Chargement des compétitions…" />
    </UiCard>

    <UiCard v-else-if="competitions.length === 0" :padded="false">
      <UiEmptyState
        title="Aucune compétition trouvée"
        description="Vérifiez l'orthographe ou cherchez un terme plus court : une ville, une ligue, un type de championnat." />
    </UiCard>

    <template v-else>
      <UiDatedList :items="competitions" :get-link="getLink">
        <template #item="{item}">
          <span class="min-w-0 flex-1">
            <span
              class="text-fg-strong group-hover:text-link block font-semibold transition-colors duration-150 sm:text-[1.0625rem]">
              {{ item.name || PLACEHOLDER }}
            </span>
            <span class="text-fg-muted mt-0.5 block text-sm">
              {{ getMeta(item) }}
            </span>
            <!-- Racine en inline-flex : on masque l'enveloppe, pas l'état. -->
            <span
              v-if="isInProgress(item.state)"
              class="mt-1 block text-sm sm:hidden">
              <CompetitionStatus :state="item.state" />
            </span>
          </span>
          <span class="text-fg-muted hidden shrink-0 text-sm sm:block">
            <CompetitionStatus :state="item.state" />
          </span>
        </template>
      </UiDatedList>

      <UiPagination
        v-if="totalPages > 1"
        :current-page="currentPage"
        :page-size="pageSize"
        :total-items="totalItems"
        :total-pages="totalPages"
        item-label="compétitions"
        class="mt-2"
        @page-change="$emit('page-change', $event)" />
    </template>
  </div>
</template>
