<script setup lang="ts">
import type {CompetitionDto} from "~/lib/types/Competition";
import {
  getGenderLabel,
  getStatusLabel,
  getStatusVariant,
  getTypeLabel,
  isInProgress,
} from "~/lib/utils/competition";
import {PLACEHOLDER} from "~/lib/utils/format";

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
      <ul class="flex flex-col gap-2.5">
        <li v-for="competition in competitions" :key="competition.id">
          <NuxtLink
            :to="`/competition/${competition.id}`"
            class="group border-line bg-surface hover:border-link flex items-center gap-4 rounded-2xl border p-3 pr-4 transition-colors duration-150 sm:gap-5">
            <UiDateTile
              :date="competition.date"
              :live="isInProgress(competition.state)" />
            <div class="min-w-0 flex-1">
              <p class="text-fg-strong font-bold sm:text-[1.0625rem]">
                {{ competition.name || PLACEHOLDER }}
              </p>
              <div class="mt-2 flex flex-wrap items-center gap-1.5">
                <UiBadge>{{ competition.league || PLACEHOLDER }}</UiBadge>
                <UiBadge variant="outline">
                  {{ getGenderLabel(competition.gender) }}
                </UiBadge>
                <UiBadge variant="outline">
                  {{ getTypeLabel(competition.type) }}
                </UiBadge>
                <UiBadge
                  :variant="getStatusVariant(competition.state)"
                  :dot="isInProgress(competition.state)"
                  class="sm:hidden">
                  {{ getStatusLabel(competition.state) }}
                </UiBadge>
              </div>
            </div>
            <UiBadge
              :variant="getStatusVariant(competition.state)"
              :dot="isInProgress(competition.state)"
              class="hidden sm:inline-flex">
              {{ getStatusLabel(competition.state) }}
            </UiBadge>
            <span
              class="bg-sunken text-fg-strong flex size-10 shrink-0 items-center justify-center rounded-full transition-transform duration-150 group-hover:translate-x-0.5"
              aria-hidden="true">
              <UiIcon name="chevron-right" />
            </span>
          </NuxtLink>
        </li>
      </ul>

      <UiPagination
        v-if="totalPages > 1"
        :current-page="currentPage"
        :page-size="pageSize"
        :total-items="totalItems"
        :total-pages="totalPages"
        item-label="compétitions"
        class="mt-4"
        @page-change="$emit('page-change', $event)" />
    </template>
  </div>
</template>
