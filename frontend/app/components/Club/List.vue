<script setup lang="ts">
import type {ClubSummaryDto} from "~/lib/types/Club";
import {getClubLink} from "~/lib/utils/club";
import {formatInteger} from "~/lib/utils/format";

/** Clubs en lignes cliquables, vers leur page. */
defineProps<{clubs: ClubSummaryDto[]}>();
</script>

<template>
  <ul
    class="border-line bg-line grid gap-px overflow-hidden rounded-xl border md:grid-cols-2">
    <li v-for="club in clubs" :key="club.name" class="md:odd:last:col-span-2">
      <NuxtLink
        :to="getClubLink(club.name)"
        class="group bg-surface hover:bg-sunken flex h-full items-center gap-4 px-5 py-3.5 transition-colors duration-150">
        <span class="min-w-0 flex-1">
          <span
            class="text-fg-strong group-hover:text-link block font-semibold transition-colors duration-150"
            >{{ club.name }}</span
          >
          <span class="text-fg-muted block text-sm tabular-nums">
            {{ formatInteger(club.athletes) }} athlète(s) ·
            {{ formatInteger(club.results) }} résultat(s)
          </span>
        </span>
      </NuxtLink>
    </li>
  </ul>
</template>
