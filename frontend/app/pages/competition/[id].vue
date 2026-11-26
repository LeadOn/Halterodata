<template>
  <div>
    <UiPageHero>
      <CompetitionHeader :competition="competition" />
    </UiPageHero>

    <div class="page-container py-14 sm:py-20">
      <UiSectionHeader title="Les" accent="résultats" />

      <UiCard :padded="false" class="overflow-hidden">
        <div
          class="border-line flex flex-col gap-4 border-b p-4 sm:p-5 lg:flex-row lg:items-center lg:justify-between">
          <div
            v-if="groupNames.length > 1"
            role="group"
            aria-label="Filtrer par catégorie"
            class="flex flex-wrap gap-1.5">
            <button
              v-for="pill in groupPills"
              :key="pill.label"
              type="button"
              :aria-pressed="pill.active"
              :class="[
                'h-10 cursor-pointer rounded-full px-4 text-sm font-semibold transition-colors duration-150',
                pill.active
                  ? 'bg-primary text-on-primary'
                  : 'bg-sunken text-fg-strong hover:bg-line',
              ]"
              @click="selectGroup(pill.value)">
              {{ pill.label }}
            </button>
          </div>
          <UiSearchInput
            v-model="searchTerm"
            label="Athlète, club, licence"
            submit-label="Filtrer"
            class="lg:w-[28rem]"
            @submit="applySearch()"
            @clear="clearSearch()" />
        </div>

        <UiLoadingState v-if="loading" label="Chargement des résultats…" />

        <UiEmptyState
          v-else-if="displayedDetails.length === 0"
          title="Aucun résultat trouvé"
          description="Vérifiez l'orthographe du nom, du club ou du numéro de licence." />

        <template v-else>
          <CompetitionResultsTable :grouped-details="groupedDetails" />

          <UiPagination
            v-if="totalPages > 1"
            :current-page="currentPage"
            :page-size="pageSize"
            :total-items="totalItems"
            :total-pages="totalPages"
            item-label="participants"
            class="px-5"
            @page-change="changePage" />

          <p
            class="border-line text-fg-muted flex flex-wrap gap-x-5 gap-y-1 border-t px-5 py-4 text-sm">
            <span>
              <span class="font-condensed text-success text-base font-bold"
                >128</span
              >
              essai réussi
            </span>
            <span>
              <span
                class="font-condensed text-danger text-base font-bold line-through"
                >(132)</span
              >
              essai manqué
            </span>
            <span>— essai non tenté</span>
            <span>Rang : au total, dans la catégorie</span>
          </p>
        </template>
      </UiCard>
    </div>
  </div>
</template>

<script setup lang="ts">
import {getCompetitionById} from "~/lib/api/competitionApi";
import {truncateForTitle} from "~/lib/utils/competition";
import {groupRankedDetails, rankDetails} from "~/lib/utils/results";
import type {RankedDetail} from "~/lib/utils/results";

const route = useRoute();

const competitionId = computed(() => {
  const rawId = Array.isArray(route.params.id)
    ? route.params.id[0]
    : route.params.id;
  const parsed = Number(rawId);
  return Number.isInteger(parsed) && parsed > 0 ? parsed : null;
});

if (competitionId.value === null) {
  throw createError({
    statusCode: 404,
    statusMessage: "Compétition introuvable.",
  });
}

const {
  data: competition,
  status,
  error,
} = await useAsyncData(
  () => `competition-${competitionId.value}`,
  () => getCompetitionById(competitionId.value as number),
  {watch: [competitionId]},
);

if (error.value) {
  throw error.value;
}

const loading = computed(() => status.value === "pending");

useSeoMeta({
  title: () =>
    competition.value?.name
      ? truncateForTitle(competition.value.name)
      : "Compétition",
  description: () => {
    const name = competition.value?.name ?? "Cette compétition";
    const league = competition.value?.league;
    const count = competition.value?.details.length ?? 0;
    return [
      league ? `${name} — ${league}.` : `${name}.`,
      count > 0 ? `${count} participants.` : null,
      "Résultats détaillés : arraché, épaulé-jeté, total.",
    ]
      .filter(Boolean)
      .join(" ");
  },
  ogTitle: () => `${competition.value?.name ?? "Compétition"} — Halterodata`,
});

const searchTerm = ref("");
const pageSize = ref(50);
const currentPage = ref(1);

/** Résultats classés par total dans chaque catégorie, sur toute la
 *  compétition : l'API renvoie l'intégralité des résultats en une réponse. */
const rankedDetails = computed(() =>
  rankDetails(competition.value?.details ?? []),
);

const groupNames = computed(() => [
  ...new Set(rankedDetails.value.map((entry) => entry.group)),
]);

/** Catégorie choisie dans les pilules ; `null` = toutes. */
const selectedGroup = ref<string | null>(null);

const groupPills = computed(() => [
  {label: "Toutes", value: null, active: selectedGroup.value === null},
  ...groupNames.value.map((group) => ({
    label: group,
    value: group,
    active: selectedGroup.value === group,
  })),
]);

/** Résultats filtrés par catégorie et par la recherche (filtrage local). */
const filteredDetails = computed<RankedDetail[]>(() => {
  const search = searchTerm.value.trim().toLowerCase();
  return rankedDetails.value.filter(({detail, group}) => {
    if (selectedGroup.value !== null && group !== selectedGroup.value) {
      return false;
    }
    if (!search) return true;
    return [
      detail.athlete?.fullName ?? "",
      detail.club ?? "",
      detail.athlete?.licenceId ?? "",
    ]
      .join(" ")
      .toLowerCase()
      .includes(search);
  });
});

const totalItems = computed(() => filteredDetails.value.length);
const totalPages = computed(() =>
  Math.max(1, Math.ceil(totalItems.value / pageSize.value)),
);

const displayedDetails = computed(() => {
  const start = (currentPage.value - 1) * pageSize.value;
  return filteredDetails.value.slice(start, start + pageSize.value);
});

const groupedDetails = computed(() =>
  groupRankedDetails(displayedDetails.value),
);

// La pagination doit rester dans les bornes quand le filtre réduit la liste.
watch([totalPages, competitionId], () => {
  if (currentPage.value > totalPages.value)
    currentPage.value = totalPages.value;
  if (currentPage.value < 1) currentPage.value = 1;
});

watch([searchTerm, selectedGroup], () => {
  currentPage.value = 1;
});

function selectGroup(group: string | null): void {
  selectedGroup.value = group;
}

/** Le filtrage est réactif ; ce handler ne fait que revenir en première page. */
function applySearch(): void {
  currentPage.value = 1;
}

function clearSearch(): void {
  searchTerm.value = "";
  applySearch();
}

function changePage(page: number): void {
  if (page < 1 || page > totalPages.value) return;
  currentPage.value = page;
}
</script>
