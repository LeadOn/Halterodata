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
            Cherchez une compétition ou une ligue.
          </p>
          <div id="recherche" class="mt-8 max-w-2xl scroll-mt-6">
            <UiSearchInput
              v-model="searchTerms"
              label="Rechercher une compétition, une ligue"
              @submit="search()"
              @clear="clearSearch()" />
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
      <section class="mb-16 sm:mb-20">
        <UiSectionHeader title="À la" accent="une" />
        <div class="grid grid-cols-1 gap-5 lg:grid-cols-2">
          <template v-if="isLoadingPinnedAthletes">
            <AthleteCardSkeleton
              v-for="skeleton in pinnedAthletesSkeletons"
              :key="`pinned-athlete-skeleton-${skeleton}`" />
          </template>
          <template v-else>
            <AthleteCard
              v-for="athlete in pinnedAthletes"
              :key="athlete.id"
              :athlete="athlete" />
          </template>
        </div>
      </section>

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
import {getAthleteById} from "~/lib/api/athleteApi";
import {getCompetitions} from "~/lib/api/competitionApi";
import {isInProgress} from "~/lib/utils/competition";
import {PLACEHOLDER, formatInteger} from "~/lib/utils/format";

/** Athlètes mis en avant : définis dans `app.config.ts`, pas ici. */
useSeoMeta({
  title: "Statistiques d'haltérophilie française",
  description:
    "Explorez les résultats des compétitions et suivez les performances des meilleurs athlètes de la Fédération Française d'haltérophilie.",
  ogTitle: "Halterodata — Statistiques d'haltérophilie française",
  ogDescription:
    "Résultats des compétitions et performances des athlètes de la Fédération Française d'haltérophilie.",
});

const {pinnedAthletes: pinnedAthleteConfig} = useAppConfig();

const {data: pinnedAthletes, status: pinnedStatus} = await useAsyncData(
  "pinned-athletes",
  async () => {
    const results = await Promise.allSettled(
      pinnedAthleteConfig.map((pinned) => getAthleteById(pinned.id)),
    );
    // Un athlète épinglé indisponible ne doit pas vider toute la section.
    return results
      .filter((result) => result.status === "fulfilled")
      .map((result) => result.value);
  },
);

const isLoadingPinnedAthletes = computed(
  () => pinnedStatus.value === "pending",
);
const pinnedAthletesSkeletons = pinnedAthleteConfig.length;

const {
  competitions,
  totalItems,
  totalPages,
  currentPage,
  pageSize,
  searchTerm: searchTerms,
  loading,
  error: competitionsError,
  search,
  clearSearch,
  setPageSize,
  changePage,
  refresh: refreshCompetitions,
} = await useCompetitionSearch({
  key: "competitions",
  fetcher: getCompetitions,
});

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
