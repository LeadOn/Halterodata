<script setup lang="ts">
import type {RouteLocationRaw} from "vue-router";
import type {RankingCategoryDto, RankingSort} from "~/lib/types/Ranking";
import {formatWeightClass} from "~/lib/utils/category";
import {getClubLink} from "~/lib/utils/club";
import {formatRankingValue} from "~/lib/utils/ranking";

/** Premiers d'une catégorie de poids, avec un lien vers le classement complet. */
defineProps<{
  category: RankingCategoryDto;
  sortBy: RankingSort;
  /** Lien vers le classement complet de la catégorie. */
  fullRankingLink: RouteLocationRaw;
}>();
</script>

<template>
  <UiCard class="flex flex-col">
    <div class="flex items-baseline justify-between gap-3">
      <h3
        class="font-display text-fg-strong text-xl font-extrabold tracking-tight uppercase">
        {{ formatWeightClass(category.weight) }}
      </h3>
      <span
        class="font-condensed text-fg-muted text-xs font-semibold tracking-wide uppercase">
        {{ category.count }} classé(s)
      </span>
    </div>
    <ol class="mt-3 flex flex-1 flex-col">
      <li
        v-for="row in category.rows"
        :key="row.athlete.id"
        class="border-line flex items-center gap-3 border-t py-2">
        <UiRankBadge :rank="row.rank" />
        <span class="min-w-0 flex-1">
          <NuxtLink
            :to="`/athlete/${row.athlete.id}`"
            class="text-fg-strong hover:text-link block truncate text-sm font-bold underline-offset-4 hover:underline">
            {{ row.athlete.fullName }}
          </NuxtLink>
          <NuxtLink
            v-if="row.club"
            :to="getClubLink(row.club)"
            class="text-fg-muted hover:text-link block truncate text-xs underline-offset-4 hover:underline">
            {{ row.club }}
          </NuxtLink>
        </span>
        <span
          class="font-condensed text-fg-strong text-lg font-bold whitespace-nowrap tabular-nums">
          {{ formatRankingValue(row.value, sortBy) }}
        </span>
      </li>
    </ol>
    <NuxtLink
      :to="fullRankingLink"
      class="text-link mt-3 text-sm font-semibold underline-offset-4 hover:underline">
      Classement complet
    </NuxtLink>
  </UiCard>
</template>
