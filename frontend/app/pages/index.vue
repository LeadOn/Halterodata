<template>
  <div>
    <UiPageHero>
      <div
        class="grid items-end gap-10 lg:grid-cols-[minmax(0,1.6fr)_minmax(0,1fr)] lg:gap-14">
        <div class="min-w-0">
          <h1
            class="font-display max-w-4xl text-[1.875rem] leading-[1.04] font-extrabold tracking-tight text-balance uppercase sm:text-5xl xl:text-[3.5rem]">
            Les résultats de l'haltérophilie française
          </h1>
          <p class="text-on-navy-muted mt-5 max-w-xl text-lg leading-relaxed">
            <template v-if="competitionCount">
              <span class="font-condensed text-on-navy text-xl font-bold">{{
                competitionCount
              }}</span>
              compétitions archivées depuis Scoresheet, chaque essai détaillé.
            </template>
            <template v-else>
              Les compétitions archivées depuis Scoresheet, chaque essai
              détaillé.
            </template>
            Cherchez un athlète, un club ou une compétition.
          </p>
          <div class="mt-7 max-w-2xl">
            <UiSearchInput
              v-model="searchInput"
              label="Athlète, licence, club, compétition"
              @submit="goToSearch()"
              @clear="searchInput = ''" />
          </div>
        </div>
        <CompetitionFeatured
          v-if="featuredCompetition"
          :competition="featuredCompetition" />
      </div>
    </UiPageHero>

    <div class="page-container py-12 sm:py-16">
      <section id="competitions" class="scroll-mt-6">
        <UiSectionHeader
          title="Compétitions"
          description="De la plus récente à la plus ancienne.">
          <UiPageSizeSelect
            :model-value="pageSize"
            @update:model-value="setPageSize" />
        </UiSectionHeader>

        <UiErrorState
          v-if="competitionsError"
          message="Impossible de charger les compétitions."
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
import {getCompetitions} from "~/lib/api/competitionApi";
import {isInProgress} from "~/lib/utils/competition";
import {formatInteger} from "~/lib/utils/format";

useSeoMeta({
  title: "Statistiques d'haltérophilie française",
  description:
    "Explorez les résultats des compétitions et suivez les performances des meilleurs athlètes de la Fédération Française d'haltérophilie.",
  ogTitle: "Halterodata — Statistiques d'haltérophilie française",
  ogDescription:
    "Résultats des compétitions et performances des athlètes de la Fédération Française d'haltérophilie.",
});

const {
  items: competitions,
  totalItems,
  totalPages,
  currentPage,
  pageSize,
  loading,
  error: competitionsError,
  setPageSize,
  changePage,
  refresh: refreshCompetitions,
} = await usePaginatedSearch({
  key: "competitions",
  fetcher: getCompetitions,
});

useUncachedOnFailure(() => Boolean(competitionsError.value));

/** La recherche de l'accueil ouvre la page de recherche, tous types confondus. */
const searchInput = ref("");

function goToSearch(): void {
  const q = searchInput.value.trim();
  if (q) void navigateTo({path: "/recherche", query: {q}});
}

/**
 * Compétition en cours mise en avant dans le bandeau, prise parmi les plus
 * récentes au chargement. Copie figée : elle ne doit pas changer quand le
 * visiteur cherche ou pagine plus bas.
 */
const featuredCompetition =
  competitions.value.find((competition) => isInProgress(competition.state)) ??
  null;

/**
 * Nombre de compétitions du bandeau : total renvoyé par l'API au chargement,
 * figé pour qu'une pagination plus bas ne le change pas. Inconnu si la liste
 * n'a pas pu être chargée : la phrase s'en passe, jamais « 0 ».
 */
const competitionCount =
  totalItems.value > 0 ? formatInteger(totalItems.value) : null;
</script>
