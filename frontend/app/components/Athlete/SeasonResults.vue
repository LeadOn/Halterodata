<script setup lang="ts">
import type {AthleteResultDto} from "~/lib/types/AthleteResult";
import {filterBySeason, getSeasons} from "~/lib/utils/athleteResults";
import {formatCategory} from "~/lib/utils/category";
import {
  formatCompetitionDate,
  getAttemptClass,
  getAttemptDisplay,
} from "~/lib/utils/competition";
import {PLACEHOLDER, formatKg, formatScore} from "~/lib/utils/format";
import {formatSeason} from "~/lib/utils/season";
import {positiveOrNull, sortRows} from "~/lib/utils/sort";
import type {SortDirection, SortValue} from "~/lib/utils/sort";

/** Résultats d'une saison, essai par essai, ou de toute la carrière. */
const props = defineProps<{results: AthleteResultDto[]}>();

const SEASON_CHOICES = 3;

const seasons = computed(() => getSeasons(props.results));
/** `undefined` : saison la plus récente ; `null` : toutes les saisons. */
const selected = ref<number | null | undefined>(undefined);
const seasonId = computed(() =>
  selected.value === undefined
    ? (seasons.value[0]?.id ?? null)
    : selected.value,
);
const seasonOptions = computed(() => [
  ...seasons.value
    .slice(0, SEASON_CHOICES)
    .map((season) => ({label: formatSeason(season.name), value: season.id})),
  {label: `Toutes · ${props.results.length}`, value: null},
]);

/** Colonnes triables : valeur de tri et sens du premier clic. */
const SORTABLE = {
  date: {get: (result) => result.date, first: "desc"},
  bodyWeight: {
    get: (result) => positiveOrNull(result.bodyWeight),
    first: "desc",
  },
  total: {get: (result) => positiveOrNull(result.total), first: "desc"},
  iwf: {get: (result) => positiveOrNull(result.iwf), first: "desc"},
  rank: {get: (result) => result.rank, first: "asc"},
} satisfies Record<
  string,
  {get: (result: AthleteResultDto) => SortValue; first: SortDirection}
>;
type SortKey = keyof typeof SORTABLE;

// Sans clic, l'ordre de l'API : du plus récent au plus ancien.
const {sort, toggle, directionOf, ariaSort} = useTableSort<SortKey>();

function sortBy(key: SortKey): void {
  toggle(key, SORTABLE[key].first);
}

const shown = computed(() => {
  const results = filterBySeason(props.results, seasonId.value);
  const current = sort.value;
  return current
    ? sortRows(results, SORTABLE[current.key].get, current.direction)
    : results;
});
const title = computed(() => {
  const season = seasons.value.find(({id}) => id === seasonId.value);
  return season ? formatSeason(season.name) : "toutes saisons";
});

/** Ligue et catégorie lisible, sous le nom de la compétition. */
function getSubtitle(result: AthleteResultDto): string {
  return [
    result.league,
    result.category ? formatCategory(result.category) : null,
  ]
    .filter(Boolean)
    .join(" · ");
}

const LIFTS = [
  {label: "Arr.", attempts: ["snatch1", "snatch2", "snatch3"]},
  {label: "É.-J.", attempts: ["cj1", "cj2", "cj3"]},
] as const;

const TH_CLASS =
  "bg-sunken text-fg-strong px-2.5 py-3 text-[0.6875rem] font-semibold tracking-wider uppercase";
const DIVIDER = "border-line border-l";
</script>

<template>
  <div>
    <UiSectionHeader :title="`Résultats ${title}`">
      <UiPillGroup
        :model-value="seasonId"
        label="Saison affichée"
        :options="seasonOptions"
        @update:model-value="selected = $event" />
    </UiSectionHeader>

    <UiEmptyState
      v-if="shown.length === 0"
      title="Aucun résultat sur cette période." />

    <UiCard v-else :padded="false" class="overflow-hidden">
      <div class="overflow-x-auto">
        <table class="w-full min-w-265 border-collapse text-sm">
          <thead>
            <tr class="border-line border-b">
              <th
                scope="col"
                :aria-sort="ariaSort('date')"
                :class="[TH_CLASS, 'pl-5 text-left']">
                <UiSortButton
                  :direction="directionOf('date')"
                  @click="sortBy('date')">
                  Date
                </UiSortButton>
              </th>
              <th scope="col" :class="[TH_CLASS, 'text-left']">Compétition</th>
              <th
                scope="col"
                :aria-sort="ariaSort('bodyWeight')"
                :class="[TH_CLASS, 'text-right']">
                <UiSortButton
                  :direction="directionOf('bodyWeight')"
                  icon-side="start"
                  @click="sortBy('bodyWeight')">
                  Poids
                </UiSortButton>
              </th>
              <template v-for="lift in LIFTS" :key="lift.label">
                <th
                  v-for="(attempt, index) in lift.attempts"
                  :key="attempt"
                  scope="col"
                  :class="[TH_CLASS, 'text-right', index === 0 ? DIVIDER : '']">
                  <template v-if="index === 0">{{ lift.label }} </template>
                  {{ index + 1 }}
                </th>
              </template>
              <th
                scope="col"
                :aria-sort="ariaSort('total')"
                :class="[TH_CLASS, DIVIDER, 'text-right']">
                <UiSortButton
                  :direction="directionOf('total')"
                  icon-side="start"
                  @click="sortBy('total')">
                  Total
                </UiSortButton>
              </th>
              <th
                scope="col"
                :aria-sort="ariaSort('iwf')"
                :class="[TH_CLASS, 'text-right']">
                <UiSortButton
                  :direction="directionOf('iwf')"
                  icon-side="start"
                  @click="sortBy('iwf')">
                  IWF
                </UiSortButton>
              </th>
              <th
                scope="col"
                :aria-sort="ariaSort('rank')"
                :class="[TH_CLASS, 'pr-5 text-center']">
                <UiSortButton
                  :direction="directionOf('rank')"
                  @click="sortBy('rank')">
                  Rang
                </UiSortButton>
              </th>
            </tr>
          </thead>
          <tbody>
            <tr
              v-for="result in shown"
              :key="result.competitionId"
              class="border-line hover:bg-sunken border-b transition-colors duration-150 last:border-b-0">
              <td
                class="font-condensed text-fg-muted py-2.5 pr-2.5 pl-5 text-base font-medium whitespace-nowrap tabular-nums">
                {{ formatCompetitionDate(result.date) }}
              </td>
              <td class="min-w-64 px-2.5 py-2.5">
                <NuxtLink
                  :to="`/competition/${result.competitionId}`"
                  class="text-fg-strong hover:text-link font-bold underline-offset-4 hover:underline">
                  {{ result.competitionName ?? PLACEHOLDER }}
                </NuxtLink>
                <span
                  class="font-condensed text-fg-muted block text-xs font-semibold tracking-wide uppercase">
                  {{ getSubtitle(result) }}
                </span>
              </td>
              <td
                class="font-condensed px-2.5 py-2.5 text-right text-base font-medium whitespace-nowrap tabular-nums">
                {{ formatKg(result.bodyWeight) }}
              </td>
              <template v-for="lift in LIFTS" :key="lift.label">
                <td
                  v-for="(attempt, index) in lift.attempts"
                  :key="attempt"
                  :class="[
                    'font-condensed px-2.5 py-2.5 text-right text-base font-semibold tabular-nums',
                    index === 0 ? DIVIDER : '',
                    getAttemptClass(result[attempt]),
                  ]">
                  {{ getAttemptDisplay(result[attempt]) }}
                </td>
              </template>
              <td
                :class="[
                  DIVIDER,
                  'font-condensed text-fg-strong px-2.5 py-2.5 text-right text-xl font-bold tabular-nums',
                ]">
                {{ formatScore(result.total) }}
              </td>
              <td
                class="font-condensed text-accent px-2.5 py-2.5 text-right text-[1.0625rem] font-bold tabular-nums">
                {{ formatScore(result.iwf) }}
              </td>
              <td class="py-2.5 pr-5 pl-2.5 text-center">
                <UiRankBadge :rank="result.rank" />
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </UiCard>
  </div>
</template>
