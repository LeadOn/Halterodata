<template>
  <div>
    <UiPageHero>
      <nav aria-label="Fil d'Ariane" class="text-on-navy-muted text-sm">
        <NuxtLink to="/" class="hover:text-on-navy">Accueil</NuxtLink>
        <span aria-hidden="true"> › </span>
        <span class="text-on-navy">Classements</span>
      </nav>
      <h1
        class="font-display mt-5 max-w-4xl text-3xl leading-[1.05] font-extrabold tracking-tight text-balance uppercase sm:text-5xl">
        L'haltérophilie française
        <span class="text-on-navy-accent">en chiffres</span>
      </h1>
      <p class="text-on-navy-muted mt-4 max-w-xl">
        Tous les résultats publiés sur Scoresheet et importés dans Halterodata,
        mis à jour après chaque import.
      </p>
      <dl class="mt-8 grid grid-cols-2 gap-3 lg:grid-cols-4">
        <div
          v-for="tile in tiles"
          :key="tile.label"
          class="bg-navy-raised/60 border-on-navy/10 rounded-2xl border px-5 py-4">
          <dd
            class="font-condensed text-4xl leading-none font-bold tabular-nums">
            {{ tile.value }}
          </dd>
          <dt class="text-on-navy-muted mt-1.5 text-sm">{{ tile.label }}</dt>
        </div>
      </dl>
    </UiPageHero>

    <div class="page-container flex flex-col gap-16 py-14 sm:gap-20 sm:py-20">
      <section>
        <UiSectionHeader
          :title="weight ? 'Classement' : 'Classements par'"
          :accent="weight ? formatWeightClass(weight) : 'catégorie'"
          description="Meilleure performance de chaque athlète senior sur la saison. Deux valeurs égales partagent le rang.">
          <UiPillGroup
            v-if="seasonOptions.length > 1"
            :model-value="ranking?.season?.id ?? null"
            label="Saison"
            :options="seasonOptions"
            @update:model-value="updateQuery({saison: $event ?? undefined})" />
        </UiSectionHeader>

        <UiCard
          :padded="false"
          class="mb-4 flex flex-col gap-3 p-4 sm:flex-row sm:items-center sm:justify-between">
          <UiPillGroup
            :model-value="sex"
            label="Sexe"
            :options="SEX_OPTIONS"
            @update:model-value="
              updateQuery({sexe: $event, categorie: undefined})
            " />
          <UiPillGroup
            :model-value="sortBy"
            label="Classer par"
            :options="sortOptions"
            @update:model-value="updateQuery({tri: $event})" />
        </UiCard>

        <UiErrorState
          v-if="rankingError"
          message="Impossible de charger les classements."
          @retry="refreshRanking()" />
        <UiEmptyState
          v-else-if="!ranking || ranking.categories.length === 0"
          title="Aucun résultat classé pour cette saison." />

        <div v-else-if="weight" class="flex flex-col gap-4">
          <NuxtLink
            :to="{query: {...route.query, categorie: undefined}}"
            class="text-link self-start text-sm font-semibold underline-offset-4 hover:underline">
            Toutes les catégories
          </NuxtLink>
          <RankingCategoryCard
            v-for="category in ranking.categories"
            :key="category.weight"
            :category="category"
            :sort-by="sortBy"
            :full-ranking-link="route.fullPath" />
        </div>

        <div v-else class="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
          <RankingCategoryCard
            v-for="category in ranking.categories"
            :key="category.weight"
            :category="category"
            :sort-by="sortBy"
            :full-ranking-link="getCategoryLink(category.weight)" />
        </div>
      </section>

      <section
        v-if="stats"
        class="grid gap-4 lg:grid-cols-[minmax(0,3fr)_minmax(0,2fr)]">
        <UiCard>
          <h2
            class="font-display text-fg-strong text-xl font-extrabold tracking-tight uppercase">
            Compétitions <span class="text-accent">par saison</span>
          </h2>
          <p class="text-fg-muted mt-1 text-sm">
            Compétitions importées ; la saison en cours est incomplète.
          </p>
          <RankingSeasonBars
            :entries="stats.competitionsPerSeason"
            class="mt-4" />
        </UiCard>
        <div class="flex flex-col gap-4">
          <UiCard>
            <h2
              class="font-display text-fg-strong text-xl font-extrabold tracking-tight uppercase">
              Top <span class="text-accent">clubs</span>
            </h2>
            <p class="text-fg-muted mt-1 text-sm">
              Somme des 6 meilleurs IWF de la saison
            </p>
            <ol class="mt-3">
              <li
                v-for="(club, index) in stats.topClubs"
                :key="club.name"
                class="border-line flex items-center gap-3 border-t py-2.5">
                <span
                  class="font-condensed text-fg-muted w-5 text-base font-bold">
                  {{ index + 1 }}
                </span>
                <NuxtLink
                  :to="getClubLink(club.name)"
                  class="text-fg-strong hover:text-link min-w-0 flex-1 truncate font-bold underline-offset-4 hover:underline">
                  {{ club.name }}
                </NuxtLink>
                <span
                  class="font-condensed text-fg-strong text-lg font-bold tabular-nums">
                  {{ formatScore(club.score) }}
                </span>
              </li>
            </ol>
          </UiCard>
          <div class="grid grid-cols-2 gap-3">
            <UiStat
              v-for="rate in nationalRates"
              :key="rate.label"
              :label="rate.label"
              :value="rate.value"
              :detail="rate.detail" />
          </div>
        </div>
      </section>
    </div>
  </div>
</template>

<script setup lang="ts">
import type {LocationQueryRaw} from "vue-router";
import {getRankings, getSiteStats} from "~/lib/api/rankingApi";
import {toPercent} from "~/lib/utils/athleteResults";
import {formatWeightClass} from "~/lib/utils/category";
import {getClubLink} from "~/lib/utils/club";
import {PLACEHOLDER, formatInteger, formatScore} from "~/lib/utils/format";
import {RANKING_SORTS, parseRankingSort} from "~/lib/utils/ranking";
import {formatSeason} from "~/lib/utils/season";

const route = useRoute();
const router = useRouter();

/** Lignes d'un classement complet (le maximum de l'API). */
const FULL_RANKING = 100;
const PREVIEW = 5;

const SEX_OPTIONS = [
  {label: "Hommes", value: "M" as const},
  {label: "Femmes", value: "F" as const},
];
const sortOptions = RANKING_SORTS.map(({value, label}) => ({value, label}));

// L'état des filtres vit dans l'URL : un lien partagé rouvre la même vue.
const seasonId = computed(() => {
  const parsed = Number(route.query.saison);
  return Number.isInteger(parsed) && parsed > 0 ? parsed : undefined;
});
const sex = computed<"M" | "F">(() => (route.query.sexe === "F" ? "F" : "M"));
const sortBy = computed(() => parseRankingSort(route.query.tri));
const weight = computed(() => {
  const raw = route.query.categorie;
  return typeof raw === "string" && /^[>+]?\d{1,3}$/.test(raw)
    ? raw
    : undefined;
});

function updateQuery(changes: LocationQueryRaw): void {
  void router.replace({query: {...route.query, ...changes}});
}

function getCategoryLink(categoryWeight: string) {
  return {query: {...route.query, categorie: categoryWeight}};
}

const {
  data: ranking,
  error: rankingError,
  refresh: refreshRanking,
} = await useAsyncData(
  () =>
    `ranking-${seasonId.value ?? "current"}-${sex.value}-${sortBy.value}-${weight.value ?? "all"}`,
  () =>
    getRankings({
      season: seasonId.value,
      sex: sex.value,
      sortBy: sortBy.value,
      weight: weight.value,
      top: weight.value ? FULL_RANKING : PREVIEW,
    }),
  {watch: [seasonId, sex, sortBy, weight]},
);

const {data: stats, error: statsError} = await useAsyncData("site-stats", () =>
  getSiteStats(),
);

useUncachedOnFailure(
  () => Boolean(rankingError.value) || Boolean(statsError.value),
);

const seasonOptions = computed(() =>
  (ranking.value?.seasons ?? [])
    .slice(0, 4)
    .map((season) => ({label: formatSeason(season.name), value: season.id})),
);

const tiles = computed(() => [
  {label: "compétitions", value: formatCount(stats.value?.competitions)},
  {label: "athlètes", value: formatCount(stats.value?.athletes)},
  {label: "clubs", value: formatCount(stats.value?.clubs)},
  {label: "résultats", value: formatCount(stats.value?.results)},
]);

/** Compteur du bandeau ; tiret si les chiffres n'ont pas pu être chargés. */
function formatCount(value: number | undefined): string {
  return value === undefined ? PLACEHOLDER : formatInteger(value);
}

const nationalRates = computed(() => {
  const success = stats.value?.seasonSuccess;
  const season = stats.value?.season;
  const detail = season ? `Saison ${formatSeason(season.name)}` : undefined;
  const format = (made: number, attempted: number): string => {
    const percent = toPercent({made, attempted});
    return percent === null ? PLACEHOLDER : `${percent} %`;
  };
  return [
    {
      label: "Réussite arraché",
      value: success
        ? format(success.snatchMade, success.snatchAttempted)
        : PLACEHOLDER,
      detail,
    },
    {
      label: "Réussite ép.-jeté",
      value: success
        ? format(success.cjMade, success.cjAttempted)
        : PLACEHOLDER,
      detail,
    },
  ];
});

useSeoMeta({
  title: "Classements",
  description:
    "Classements de l'haltérophilie française par catégorie de poids, au total, aux points IWF, à l'arraché et à l'épaulé-jeté, et chiffres de la saison.",
});
</script>
