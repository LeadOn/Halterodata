<script setup lang="ts">
import type {CompetitionDetailedDto} from "~/lib/types/Competition";
import {
  formatLongDate,
  getGenderLabel,
  getTypeLabel,
} from "~/lib/utils/competition";
import {PLACEHOLDER, formatInteger} from "~/lib/utils/format";
import {countResults} from "~/lib/utils/results";

/** En-tête de la page compétition, dans le bandeau marine. */
const props = defineProps<{competition?: CompetitionDetailedDto | null}>();

const state = computed(() => props.competition?.state ?? -1);

/** Date, ligue, sexe et type, sous le titre. */
const meta = computed(() =>
  [
    formatLongDate(props.competition?.date ?? null),
    props.competition?.league,
    getGenderLabel(props.competition?.gender ?? -1),
    getTypeLabel(props.competition?.type ?? false),
  ]
    .filter(Boolean)
    .join(" · "),
);

const counters = computed(() => {
  const counts = countResults(props.competition?.details ?? []);
  return [
    {label: "Participants", value: counts.participants},
    {label: "Catégories", value: counts.groups},
    {label: "Clubs", value: counts.clubs},
  ].map((counter) => ({...counter, value: formatInteger(counter.value)}));
});
</script>

<template>
  <div>
    <nav aria-label="Fil d'Ariane" class="text-on-navy-muted text-sm">
      <ol class="flex flex-wrap items-center gap-1.5">
        <li><NuxtLink to="/" class="hover:text-on-navy">Accueil</NuxtLink></li>
        <li aria-hidden="true">›</li>
        <li>
          <NuxtLink to="/#competitions" class="hover:text-on-navy">
            Compétitions
          </NuxtLink>
        </li>
      </ol>
    </nav>

    <h1
      class="font-display mt-5 max-w-5xl text-2xl leading-[1.1] font-extrabold tracking-tight text-balance uppercase sm:text-4xl">
      {{ competition?.name || "Compétition" }}
    </h1>
    <p class="text-on-navy-muted mt-3">
      {{ meta || PLACEHOLDER }}
      <span class="whitespace-nowrap">
        <span aria-hidden="true">·&nbsp;</span>
        <CompetitionStatus :state="state" on-navy />
      </span>
    </p>

    <UiFactList :facts="counters" class="mt-8 max-w-3xl" />
  </div>
</template>
