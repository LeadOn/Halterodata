<script setup lang="ts">
import {getAttemptClass, getAttemptDisplay} from "~/lib/utils/competition";
import {PLACEHOLDER, formatKg, formatScore} from "~/lib/utils/format";
import type {RankedDetail, ResultSortKey} from "~/lib/utils/results";
import {getClubLink} from "~/lib/utils/club";
import {getSortDirection, toAriaSort} from "~/lib/utils/sort";
import type {SortDirection, SortState} from "~/lib/utils/sort";

/**
 * Résultats par catégorie. Un groupe sans intitulé (`""`) est une liste
 * triée sur toute la compétition : la catégorie passe alors sous le nom.
 * Le tri vit dans la page, qui pagine après avoir trié.
 */
const props = defineProps<{
  groupedDetails: [string, RankedDetail[]][];
  sort: SortState<ResultSortKey> | null;
}>();

defineEmits<{sort: [key: ResultSortKey]}>();

function directionOf(key: ResultSortKey): SortDirection | null {
  return getSortDirection(props.sort, key);
}

function ariaSort(key: ResultSortKey): "ascending" | "descending" | "none" {
  return toAriaSort(directionOf(key));
}

/** Clé de rendu stable pour une ligne de résultat. */
function trackById(index: number, item: RankedDetail): number {
  return item.detail.athlete?.id ?? item.detail.athlete?.licenceId ?? index;
}

function getAthleteLink(entry: RankedDetail): string | undefined {
  const id = entry.detail.athlete?.id;
  return id ? `/athlete/${id}` : undefined;
}

const LIFTS = [
  {
    label: "Arr.",
    best: "bestSnatch",
    bestLabel: "Arraché",
    sortKey: "snatch",
    attempts: ["snatch1", "snatch2", "snatch3"],
  },
  {
    label: "É.-J.",
    best: "bestCj",
    bestLabel: "Ép.-jeté",
    sortKey: "cj",
    attempts: ["cj1", "cj2", "cj3"],
  },
] as const;

/** Colonnes : rang, athlète, club, poids, 2 × (3 essais + meilleur), total, IWF. */
const COLUMN_COUNT = 14;

const TH_CLASS =
  "bg-sunken text-fg-strong px-2.5 py-3 text-[0.6875rem] font-semibold tracking-wider uppercase";
const DIVIDER = "border-line border-l";
/** Première colonne de nom, figée au défilement horizontal (mobile). */
const STICKY_CELL =
  "bg-surface group-hover:bg-sunken sticky left-0 z-10 transition-colors duration-150";
</script>

<template>
  <div class="overflow-x-auto">
    <table class="w-full min-w-265 border-collapse text-sm">
      <thead>
        <tr class="border-line border-b">
          <th scope="col" :class="[TH_CLASS, 'w-12 pl-5 text-center']">
            <span aria-hidden="true">#</span>
            <span class="sr-only">Rang</span>
          </th>
          <th
            scope="col"
            :aria-sort="ariaSort('name')"
            :class="[TH_CLASS, 'sticky left-0 z-10 text-left']">
            <UiSortButton
              :direction="directionOf('name')"
              @click="$emit('sort', 'name')">
              Athlète
            </UiSortButton>
          </th>
          <th
            scope="col"
            :aria-sort="ariaSort('club')"
            :class="[TH_CLASS, 'text-left']">
            <UiSortButton
              :direction="directionOf('club')"
              @click="$emit('sort', 'club')">
              Club
            </UiSortButton>
          </th>
          <th
            scope="col"
            :aria-sort="ariaSort('bodyWeight')"
            :class="[TH_CLASS, 'text-right']">
            <UiSortButton
              :direction="directionOf('bodyWeight')"
              icon-side="start"
              @click="$emit('sort', 'bodyWeight')">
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
            <th
              scope="col"
              :aria-sort="ariaSort(lift.sortKey)"
              :class="[TH_CLASS, 'text-right']">
              <UiSortButton
                :direction="directionOf(lift.sortKey)"
                icon-side="start"
                @click="$emit('sort', lift.sortKey)">
                {{ lift.bestLabel }}
              </UiSortButton>
            </th>
          </template>
          <th
            scope="col"
            :aria-sort="ariaSort('total')"
            :class="[TH_CLASS, DIVIDER, 'text-right']">
            <UiSortButton
              :direction="directionOf('total')"
              icon-side="start"
              @click="$emit('sort', 'total')">
              Total
            </UiSortButton>
          </th>
          <th
            scope="col"
            :aria-sort="ariaSort('iwf')"
            :class="[TH_CLASS, 'pr-5 text-right']">
            <UiSortButton
              :direction="directionOf('iwf')"
              icon-side="start"
              @click="$emit('sort', 'iwf')">
              IWF
            </UiSortButton>
          </th>
        </tr>
      </thead>
      <tbody v-for="[groupKey, entries] in groupedDetails" :key="groupKey">
        <tr v-if="groupKey">
          <th
            scope="colgroup"
            :colspan="COLUMN_COUNT"
            class="border-fg-strong bg-surface font-condensed text-fg-strong border-b-2 px-5 pt-6 pb-1.5 text-left text-xl leading-none font-bold">
            {{ groupKey }}
          </th>
        </tr>
        <tr
          v-for="(entry, index) in entries"
          :key="trackById(index, entry)"
          class="group border-line hover:bg-sunken border-b transition-colors duration-150">
          <td class="py-2.5 pr-2.5 pl-5 text-center">
            <UiRankBadge :rank="entry.rank" />
          </td>
          <th
            scope="row"
            :class="[
              STICKY_CELL,
              'min-w-48 px-2.5 py-2.5 text-left font-normal',
            ]">
            <NuxtLink
              v-if="getAthleteLink(entry)"
              :to="getAthleteLink(entry)"
              class="text-fg-strong hover:text-link font-bold underline-offset-4 hover:underline">
              {{ entry.detail.athlete?.fullName || PLACEHOLDER }}
            </NuxtLink>
            <span v-else class="text-fg-strong font-bold">
              {{ entry.detail.athlete?.fullName || PLACEHOLDER }}
            </span>
            <span
              class="font-condensed text-fg-muted block text-sm font-medium tabular-nums">
              <template v-if="!groupKey">{{ entry.group }} · </template>
              {{ entry.detail.athlete?.birthYear ?? PLACEHOLDER }}
              <template v-if="entry.detail.athlete?.licenceId">
                · lic. {{ entry.detail.athlete.licenceId }}
              </template>
            </span>
          </th>
          <td class="text-fg-muted px-2.5 py-2.5 text-[0.8125rem] uppercase">
            <NuxtLink
              v-if="entry.detail.club"
              :to="getClubLink(entry.detail.club)"
              class="hover:text-link underline-offset-4 hover:underline">
              {{ entry.detail.club }}
            </NuxtLink>
            <template v-else>{{ PLACEHOLDER }}</template>
          </td>
          <td
            class="font-condensed px-2.5 py-2.5 text-right text-base font-medium whitespace-nowrap tabular-nums">
            {{ formatKg(entry.detail.bodyWeight) }}
          </td>
          <template v-for="lift in LIFTS" :key="lift.label">
            <td
              v-for="(attempt, attemptIndex) in lift.attempts"
              :key="attempt"
              :class="[
                'font-condensed px-2.5 py-2.5 text-right text-base font-semibold tabular-nums',
                attemptIndex === 0 ? DIVIDER : '',
                getAttemptClass(entry.detail[attempt]),
              ]">
              {{ getAttemptDisplay(entry.detail[attempt]) }}
            </td>
            <td
              class="font-condensed text-fg-strong px-2.5 py-2.5 text-right text-[1.0625rem] font-bold tabular-nums">
              {{ formatScore(entry.detail[lift.best]) }}
            </td>
          </template>
          <td
            :class="[
              DIVIDER,
              'font-condensed text-fg-strong px-2.5 py-2.5 text-right text-xl font-bold tabular-nums',
            ]">
            {{ formatScore(entry.detail.total) }}
          </td>
          <td
            class="font-condensed text-accent py-2.5 pr-5 pl-2.5 text-right text-[1.0625rem] font-bold tabular-nums">
            {{ formatScore(entry.detail.iwf) }}
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
