<template>
  <div>
    <UiPageHero>
      <div class="flex flex-wrap items-center gap-10 lg:gap-14">
        <div class="min-w-0 flex-[999_1_34rem]">
          <h1
            class="font-display text-[1.75rem] leading-[1.05] font-extrabold tracking-tight text-balance uppercase sm:text-6xl">
            Les résultats de l'haltérophilie
            <span class="text-on-navy-accent">française</span>
          </h1>
          <p class="text-on-navy-muted mt-5 max-w-xl text-lg leading-relaxed">
            Toutes les compétitions, tous les essais, toutes les barres.
            Cherchez un athlète, un club ou une compétition.
          </p>
          <div class="mt-8 max-w-2xl">
            <UiSearchInput
              v-model="searchInput"
              label="Athlète, licence, club, compétition"
              @submit="goToSearch()"
              @clear="searchInput = ''" />
          </div>
        </div>
        <CompetitionFeatured
          v-if="featuredCompetition"
          :competition="featuredCompetition"
          class="flex-[1_1_22rem]" />
      </div>

      <dl class="mt-10 grid grid-cols-1 gap-3 sm:mt-12 sm:grid-cols-3">
        <div
          v-for="tile in heroTiles"
          :key="tile.label"
          class="border-on-navy/10 bg-navy-raised/60 flex flex-col-reverse rounded-2xl border px-5 py-4">
          <dt class="text-on-navy-muted mt-1.5 text-sm">{{ tile.label }}</dt>
          <dd
            class="font-condensed text-4xl leading-none font-bold tabular-nums">
            {{ tile.value }}
          </dd>
        </div>
      </dl>
    </UiPageHero>

    <div class="page-container py-14 sm:py-20">
      <section id="competitions" class="scroll-mt-6">
        <UiSectionHeader
          title="Les dernières"
          accent="compétitions"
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
import {PLACEHOLDER, formatInteger} from "~/lib/utils/format";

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
 * Compteurs du bandeau. Le nombre de compétitions est le total renvoyé par
 * l'API au chargement, sans recherche : copie figée pour qu'une recherche
 * plus bas ne le change pas.
 */
const heroTiles = [
  {
    // Total inconnu si la liste n'a pas pu être chargée : jamais « 0 ».
    value: totalItems.value > 0 ? formatInteger(totalItems.value) : PLACEHOLDER,
    label: "compétitions archivées",
  },
  {value: "3 × 2", label: "essais détaillés par athlète"},
  {value: "FFHM", label: "source : Scoresheet"},
];
</script>
