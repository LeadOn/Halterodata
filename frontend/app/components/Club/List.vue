<script setup lang="ts">
import type {ClubSummaryDto} from "~/lib/types/Club";
import {getClubLink} from "~/lib/utils/club";
import {formatInteger} from "~/lib/utils/format";

/** Clubs en lignes cliquables, vers leur page. */
defineProps<{clubs: ClubSummaryDto[]}>();
</script>

<template>
  <ul class="grid gap-2 md:grid-cols-2">
    <li v-for="club in clubs" :key="club.name">
      <NuxtLink
        :to="getClubLink(club.name)"
        class="border-line bg-surface hover:border-line-strong flex items-center gap-4 rounded-2xl border px-5 py-4 transition-colors duration-150">
        <span class="min-w-0 flex-1">
          <span class="text-fg-strong block font-bold">{{ club.name }}</span>
          <span class="text-fg-muted block text-sm tabular-nums">
            {{ formatInteger(club.athletes) }} athlète(s) ·
            {{ formatInteger(club.results) }} résultat(s)
          </span>
        </span>
        <UiIcon name="chevron-right" class="text-fg-muted shrink-0" />
      </NuxtLink>
    </li>
  </ul>
</template>
