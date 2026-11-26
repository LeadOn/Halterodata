<script setup lang="ts">
import type {CompetitionDto} from "~/lib/types/Competition";
import {getGenderLabel, getTypeLabel} from "~/lib/utils/competition";
import {PLACEHOLDER} from "~/lib/utils/format";

/** Carte « à la une » du bandeau d'accueil : une compétition en cours. */
defineProps<{competition: CompetitionDto}>();
</script>

<template>
  <NuxtLink
    :to="`/competition/${competition.id}`"
    class="group border-on-navy/15 bg-navy-raised/75 hover:border-on-navy/40 block rounded-3xl border p-6 transition-colors duration-150">
    <div class="flex items-start justify-between gap-4">
      <UiDateTile :date="competition.date" live />
      <span
        class="bg-on-navy text-tricolor-red font-condensed inline-flex items-center gap-1.5 rounded-full px-3 py-1 text-sm font-semibold tracking-wide uppercase">
        <span
          class="bg-tricolor-red size-2 animate-pulse rounded-full"
          aria-hidden="true" />
        En cours
      </span>
    </div>
    <p
      class="font-condensed text-on-navy-muted mt-5 text-sm font-semibold tracking-wide uppercase">
      À la une · {{ competition.league || PLACEHOLDER }}
    </p>
    <h2 class="mt-1 text-xl leading-snug font-bold sm:text-2xl">
      {{ competition.name || PLACEHOLDER }}
    </h2>
    <p class="text-on-navy-muted mt-2 text-sm">
      {{ getGenderLabel(competition.gender) }} ·
      {{ getTypeLabel(competition.type) }}
    </p>
    <p class="mt-5 flex items-center gap-2 font-semibold">
      Voir les résultats
      <UiIcon
        name="arrow-right"
        class="transition-transform duration-150 group-hover:translate-x-0.5" />
    </p>
  </NuxtLink>
</template>
