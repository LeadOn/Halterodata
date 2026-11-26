<template>
  <div>
    <UiPageHero>
      <AthleteProfile v-if="athlete" :athlete="athlete" />
      <div v-else class="flex items-center gap-10" aria-hidden="true">
        <div class="bg-navy-raised size-44 animate-pulse rounded-3xl" />
        <div class="bg-navy-raised h-12 w-2/3 animate-pulse rounded-xl" />
      </div>
    </UiPageHero>

    <div class="page-container py-14 sm:py-20">
      <section v-if="athlete" class="mb-16 sm:mb-20">
        <UiSectionHeader title="Records" accent="personnels" />
        <AthleteRecords :athlete="athlete" />
      </section>

      <section>
        <UiSectionHeader
          title="Ses"
          accent="compétitions"
          description="De la plus récente à la plus ancienne.">
          <UiPageSizeSelect
            :model-value="pageSize"
            @update:model-value="setPageSize" />
        </UiSectionHeader>

        <UiSearchInput
          v-model="searchTerm"
          label="Rechercher une compétition, une ligue"
          class="mb-5"
          @submit="search()"
          @clear="clearSearch()" />

        <UiErrorState
          v-if="competitionsError"
          message="Impossible de charger les compétitions de cet athlète."
          @retry="refreshCompetitions()" />

        <CompetitionList
          :competitions="competitions"
          :loading="loading"
          :current-page="currentPage"
          :page-size="pageSize"
          :total-items="totalItems"
          :total-pages="totalPages"
          @page-change="changePage" />
      </section>
    </div>
  </div>
</template>

<script setup lang="ts">
import {getAthleteById} from "~/lib/api/athleteApi";
import {getCompetitionsByAthleteId} from "~/lib/api/competitionApi";
import type {CompetitionSearchParams} from "~/lib/api/competitionApi";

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

useSeoMeta({
  title: () => athlete.value?.fullName ?? "Athlète",
  description: () => {
    const name = athlete.value?.fullName ?? "Cet athlète";
    const club = athlete.value?.currentClub;
    const best = athlete.value?.bestStats?.total;
    const parts = [
      club ? `${name} — ${club}.` : `${name}.`,
      best ? `Meilleur total : ${best} kg.` : null,
      "Historique des compétitions et performances.",
    ].filter(Boolean);
    return parts.join(" ");
  },
  ogTitle: () => `${athlete.value?.fullName ?? "Athlète"} — Halterodata`,
});

const {
  competitions,
  totalItems,
  totalPages,
  currentPage,
  pageSize,
  searchTerm,
  loading,
  error: competitionsError,
  search,
  clearSearch,
  setPageSize,
  changePage,
  refresh: refreshCompetitions,
} = await useCompetitionSearch({
  key: () => `athlete-${athleteId.value}-competitions`,
  fetcher: (params: CompetitionSearchParams) =>
    getCompetitionsByAthleteId(athleteId.value as number, params),
  watchSources: [athleteId],
});
</script>
