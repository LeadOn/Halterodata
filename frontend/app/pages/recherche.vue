<template>
  <div>
    <UiPageHero>
      <nav aria-label="Fil d'Ariane" class="text-on-navy-muted text-sm">
        <NuxtLink to="/" class="hover:text-on-navy">Accueil</NuxtLink>
        <span aria-hidden="true"> › </span>
        <span class="text-on-navy">Recherche</span>
      </nav>
      <h1
        class="font-display mt-5 text-3xl leading-[1.05] font-extrabold tracking-tight text-balance uppercase sm:text-5xl">
        <template v-if="query">
          Résultats pour
          <span class="text-on-navy-accent">« {{ query }} »</span>
        </template>
        <template v-else>
          Rechercher
          <span class="text-on-navy-accent">sur le site</span>
        </template>
      </h1>
      <UiSearchInput
        v-model="input"
        label="Athlète, licence, club, compétition, ligue"
        class="mt-8 max-w-2xl"
        @submit="submit()"
        @clear="clear()" />
    </UiPageHero>

    <div class="page-container py-14 sm:py-20">
      <UiEmptyState
        v-if="!query"
        title="Que cherchez-vous ?"
        description="Un nom d'athlète (dans n'importe quel ordre), un numéro de licence, un club, une compétition ou une ligue." />

      <UiErrorState
        v-else-if="error"
        message="La recherche n'a pas pu aboutir."
        @retry="refresh()" />

      <template v-else-if="results">
        <UiPillGroup
          :model-value="activeType"
          label="Type de résultat"
          :options="typeOptions"
          class="mb-6"
          @update:model-value="selectType" />

        <UiEmptyState
          v-if="activePage.total === 0"
          :title="EMPTY_TITLES[activeType]"
          description="Vérifiez l'orthographe ou cherchez un terme plus court." />
        <template v-else>
          <AthleteList
            v-if="activeType === 'athletes'"
            :athletes="results.athletes.results" />
          <ClubList
            v-else-if="activeType === 'clubs'"
            :clubs="results.clubs.results" />
          <CompetitionList
            v-else
            :competitions="results.competitions.results"
            :loading="status === 'pending'"
            :current-page="page"
            :page-size="PAGE_SIZE"
            :total-items="results.competitions.total"
            :total-pages="totalPages"
            @page-change="changePage" />

          <UiPagination
            v-if="activeType !== 'competitions'"
            class="mt-6"
            :current-page="page"
            :page-size="PAGE_SIZE"
            :total-items="activePage.total"
            :total-pages="totalPages"
            :item-label="activeType === 'athletes' ? 'athlètes' : 'clubs'"
            @page-change="changePage" />
        </template>
      </template>
    </div>
  </div>
</template>

<script setup lang="ts">
import type {LocationQueryRaw} from "vue-router";
import {getAthletes} from "~/lib/api/athleteApi";
import {getClubs} from "~/lib/api/clubApi";
import {getCompetitions} from "~/lib/api/competitionApi";
import {formatInteger} from "~/lib/utils/format";
import {getTotalPages} from "~/lib/utils/pagination";

type ResultType = "athletes" | "clubs" | "competitions";

const PAGE_SIZE = 20;
const TYPES: readonly ResultType[] = ["athletes", "clubs", "competitions"];
const TYPE_LABELS: Record<ResultType, string> = {
  athletes: "Athlètes",
  clubs: "Clubs",
  competitions: "Compétitions",
};
const EMPTY_TITLES: Record<ResultType, string> = {
  athletes: "Aucun athlète trouvé.",
  clubs: "Aucun club trouvé.",
  competitions: "Aucune compétition trouvée.",
};

const route = useRoute();
const router = useRouter();

// La recherche vit dans l'URL (`?q=`, `?type=`, `?page=`) : un lien partagé
// rouvre les mêmes résultats, et Précédent revient à la recherche d'avant.
const query = computed(() =>
  typeof route.query.q === "string" ? route.query.q.trim() : "",
);
const requestedType = computed(() =>
  TYPES.find((type) => type === route.query.type),
);
const page = computed(() => {
  const parsed = Number(route.query.page);
  return Number.isInteger(parsed) && parsed > 0 ? parsed : 1;
});

const input = ref(query.value);
watch(query, (value) => {
  input.value = value;
});

function updateQuery(changes: LocationQueryRaw): void {
  void router.push({query: {...route.query, ...changes}});
}

function submit(): void {
  const q = input.value.trim();
  if (q) updateQuery({q, type: undefined, page: undefined});
}

function clear(): void {
  input.value = "";
  void router.push({query: {}});
}

const {
  data: results,
  error,
  status,
  refresh,
} = await useAsyncData(
  () => `search-${query.value}-${requestedType.value ?? "auto"}-${page.value}`,
  async () => {
    if (!query.value) return null;
    // Seul l'onglet ouvert change de page ; les autres donnent leur total.
    const pageOf = (type: ResultType) =>
      type === requestedType.value ? page.value : 1;
    const params = (type: ResultType) => ({
      keywords: query.value,
      page: pageOf(type),
      size: PAGE_SIZE,
    });
    const [athletes, clubs, competitions] = await Promise.all([
      getAthletes(params("athletes")),
      getClubs(params("clubs")),
      getCompetitions(params("competitions")),
    ]);
    return {athletes, clubs, competitions};
  },
  {watch: [query, requestedType, page]},
);

/** Onglet ouvert : celui de l'URL, sinon le premier qui a des résultats. */
const activeType = computed<ResultType>(() => {
  if (requestedType.value) return requestedType.value;
  const data = results.value;
  return TYPES.find((type) => (data?.[type].total ?? 0) > 0) ?? "athletes";
});

const activePage = computed(
  () =>
    results.value?.[activeType.value] ?? {total: 0, resultsPerPage: PAGE_SIZE},
);
const totalPages = computed(() =>
  getTotalPages(activePage.value.total, activePage.value.resultsPerPage),
);

const typeOptions = computed(() =>
  TYPES.map((type) => ({
    label: `${TYPE_LABELS[type]} · ${formatInteger(results.value?.[type].total ?? 0)}`,
    value: type,
  })),
);

function selectType(type: ResultType): void {
  updateQuery({type, page: undefined});
}

function changePage(target: number): void {
  if (target < 1 || target > totalPages.value) return;
  updateQuery({type: activeType.value, page: target});
}

useSeoMeta({
  title: () => (query.value ? `Recherche « ${query.value} »` : "Recherche"),
  description:
    "Rechercher un athlète, un club ou une compétition d'haltérophilie française.",
  robots: "noindex",
});
</script>
