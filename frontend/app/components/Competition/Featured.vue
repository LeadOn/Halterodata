<script setup lang="ts">
import type {CompetitionDto} from "~/lib/types/Competition";
import {
  formatLongDate,
  getGenderLabel,
  getTypeLabel,
} from "~/lib/utils/competition";
import {PLACEHOLDER} from "~/lib/utils/format";

/** Compétition en cours mise en avant dans le bandeau d'accueil. */
const props = defineProps<{competition: CompetitionDto}>();

const meta = computed(() =>
  [
    props.competition.league,
    getGenderLabel(props.competition.gender),
    getTypeLabel(props.competition.type),
  ]
    .filter(Boolean)
    .join(" · "),
);
</script>

<template>
  <NuxtLink
    :to="`/competition/${competition.id}`"
    class="group border-on-navy/15 hover:border-on-navy-accent block border-t-2 pt-5 transition-colors duration-150">
    <p
      class="text-on-navy-accent flex items-center gap-2 text-sm font-semibold">
      <span class="relative flex size-2" aria-hidden="true">
        <span
          class="bg-primary absolute inset-0 animate-ping rounded-full opacity-60" />
        <span class="bg-primary relative size-2 rounded-full" />
      </span>
      En cours · {{ formatLongDate(competition.date) }}
    </p>
    <h2 class="mt-2 text-xl leading-snug font-bold text-balance sm:text-2xl">
      {{ competition.name || PLACEHOLDER }}
    </h2>
    <p class="text-on-navy-muted mt-1.5 text-sm">{{ meta }}</p>
    <p class="mt-4 flex items-center gap-2 text-sm font-semibold">
      Voir les résultats
      <UiIcon
        name="arrow-right"
        class="transition-transform duration-150 group-hover:translate-x-0.5" />
    </p>
  </NuxtLink>
</template>
