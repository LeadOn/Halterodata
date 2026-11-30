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
  <div class="flex flex-col">
    <div
      class="border-fg-strong flex items-baseline justify-between gap-3 border-b-2 pb-1.5">
      <h3
        class="font-condensed text-fg-strong text-[1.625rem] leading-none font-bold">
        {{ formatWeightClass(category.weight) }}
      </h3>
      <span class="text-fg-muted text-sm">
        {{ category.count }} classé(s)
      </span>
    </div>
    <ol class="flex flex-1 flex-col">
      <li
        v-for="row in category.rows"
        :key="row.athlete.id"
        class="border-line flex items-center gap-3 border-b py-2">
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
      class="text-link mt-3 self-start text-sm font-semibold underline-offset-4 hover:underline">
      Classement complet
    </NuxtLink>
  </div>
</template>
