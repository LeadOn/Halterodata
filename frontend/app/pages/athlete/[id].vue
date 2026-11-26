<template>
  <div>
    <UiPageHero>
      <AthleteProfile v-if="athlete" :athlete="athlete" />
      <div v-else class="flex items-center gap-10" aria-hidden="true">
        <div class="bg-navy-raised size-44 animate-pulse rounded-3xl" />
        <div class="bg-navy-raised h-12 w-2/3 animate-pulse rounded-xl" />
      </div>
    </UiPageHero>

    <nav
      aria-label="Sections de la fiche"
      class="border-line bg-surface sticky top-0 z-20 border-b">
      <div
        class="page-container text-fg-muted flex gap-6 overflow-x-auto text-[0.9375rem] font-semibold whitespace-nowrap sm:gap-8">
        <a
          v-for="section in SECTIONS"
          :key="section.id"
          :href="`#${section.id}`"
          class="hover:text-fg-strong hover:border-primary border-b-[3px] border-transparent py-4 transition-colors duration-150">
          {{ section.label }}
        </a>
      </div>
    </nav>

    <div class="page-container py-14 sm:py-20">
      <UiErrorState
        v-if="resultsError"
        message="Impossible de charger les résultats de cet athlète."
        @retry="refreshResults()" />

      <UiLoadingState v-else-if="!results" />

      <div v-else class="flex flex-col gap-16 sm:gap-20">
        <section id="records" class="scroll-mt-20">
          <AthleteRecords :results="results" />
        </section>
        <section id="progression" class="scroll-mt-20">
          <AthleteProgress :results="results" />
        </section>
        <section id="reussite" class="scroll-mt-20">
          <AthleteSuccess :results="results" />
        </section>
        <section id="resultats" class="scroll-mt-20">
          <AthleteSeasonResults :results="results" />
        </section>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import {getAthleteById, getAthleteResults} from "~/lib/api/athleteApi";

const SECTIONS = [
  {id: "records", label: "Records"},
  {id: "progression", label: "Progression"},
  {id: "reussite", label: "Réussite"},
  {id: "resultats", label: "Résultats"},
] as const;

const route = useRoute();

const athleteId = computed(() => {
  const rawId = Array.isArray(route.params.id)
    ? route.params.id[0]
    : route.params.id;
  const parsed = Number(rawId);
  return Number.isInteger(parsed) && parsed > 0 ? parsed : null;
});

if (athleteId.value === null) {
  throw createError({statusCode: 404, statusMessage: "Athlète introuvable."});
}

const {data: athlete, error: athleteError} = await useAsyncData(
  () => `athlete-${athleteId.value}`,
  () => getAthleteById(athleteId.value as number),
  {watch: [athleteId]},
);

if (athleteError.value) {
  throw athleteError.value;
}

const {
  data: results,
  error: resultsError,
  refresh: refreshResults,
} = await useAsyncData(
  () => `athlete-${athleteId.value}-results`,
  () => getAthleteResults(athleteId.value as number),
  {watch: [athleteId]},
);

useUncachedOnFailure(() => Boolean(resultsError.value));

useSeoMeta({
  title: () => athlete.value?.fullName ?? "Athlète",
  description: () => {
    const name = athlete.value?.fullName ?? "Cet athlète";
    const club = athlete.value?.currentClub;
    const best = athlete.value?.bestStats?.total;
    const parts = [
      club ? `${name} — ${club}.` : `${name}.`,
      best ? `Meilleur total : ${best} kg.` : null,
      "Records, progression par saison, réussite des essais et résultats.",
    ].filter(Boolean);
    return parts.join(" ");
  },
  ogTitle: () => `${athlete.value?.fullName ?? "Athlète"} — Halterodata`,
});
</script>
