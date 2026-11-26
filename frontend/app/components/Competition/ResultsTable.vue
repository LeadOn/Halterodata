<script setup lang="ts">
import {getAttemptClass, getAttemptDisplay} from "~/lib/utils/competition";
import {PLACEHOLDER, formatKg, formatScore} from "~/lib/utils/format";
import {getMedal} from "~/lib/utils/results";
import type {Medal, RankedDetail} from "~/lib/utils/results";

defineProps<{groupedDetails: [string, RankedDetail[]][]}>();

/** Clé de rendu stable pour une ligne de résultat. */
function trackById(index: number, item: RankedDetail): number {
  return item.detail.athlete?.id ?? item.detail.athlete?.licenceId ?? index;
}

function getAthleteLink(entry: RankedDetail): string | undefined {
  const id = entry.detail.athlete?.id;
  return id ? `/athlete/${id}` : undefined;
}

const MEDAL_CLASSES: Record<Medal, string> = {
  gold: "bg-medal-gold",
  silver: "bg-medal-silver",
  bronze: "bg-medal-bronze",
};

function getMedalClass(rank: number | null): string | undefined {
  const medal = getMedal(rank);
  return medal ? MEDAL_CLASSES[medal] : undefined;
}

const LIFTS = [
  {
    label: "Arr.",
    best: "bestSnatch",
    bestLabel: "Arraché",
    attempts: ["snatch1", "snatch2", "snatch3"],
  },
  {
    label: "É.-J.",
    best: "bestCj",
    bestLabel: "Ép.-jeté",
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
          <th scope="col" :class="[TH_CLASS, 'sticky left-0 z-10 text-left']">
            Athlète
          </th>
          <th scope="col" :class="[TH_CLASS, 'text-left']">Club</th>
          <th scope="col" :class="[TH_CLASS, 'text-right']">Poids</th>
          <template v-for="lift in LIFTS" :key="lift.label">
            <th
              v-for="(attempt, index) in lift.attempts"
              :key="attempt"
              scope="col"
              :class="[TH_CLASS, 'text-right', index === 0 ? DIVIDER : '']">
              <template v-if="index === 0">{{ lift.label }} </template>
              {{ index + 1 }}
            </th>
            <th scope="col" :class="[TH_CLASS, 'text-right']">
              {{ lift.bestLabel }}
            </th>
          </template>
          <th scope="col" :class="[TH_CLASS, DIVIDER, 'text-right']">Total</th>
          <th scope="col" :class="[TH_CLASS, 'pr-5 text-right']">IWF</th>
        </tr>
      </thead>
      <tbody v-for="[groupKey, entries] in groupedDetails" :key="groupKey">
        <tr>
          <th
            scope="colgroup"
            :colspan="COLUMN_COUNT"
            class="border-fg-strong bg-surface font-display text-fg-strong border-b-2 px-5 pt-5 pb-2.5 text-left text-base font-extrabold tracking-tight uppercase">
            {{ groupKey }}
          </th>
        </tr>
        <tr
          v-for="(entry, index) in entries"
          :key="trackById(index, entry)"
          class="group border-line hover:bg-sunken border-b transition-colors duration-150">
          <td class="py-2.5 pr-2.5 pl-5 text-center">
            <span
              v-if="getMedalClass(entry.rank)"
              :class="[
                'font-condensed text-navy inline-flex size-7 items-center justify-center rounded-full text-base font-bold',
                getMedalClass(entry.rank),
              ]">
              {{ entry.rank }}
            </span>
            <span
              v-else
              class="font-condensed text-fg-muted text-base font-bold tabular-nums">
              {{ entry.rank ?? PLACEHOLDER }}
            </span>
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
              {{ entry.detail.athlete?.birthYear ?? PLACEHOLDER }}
              <template v-if="entry.detail.athlete?.licenceId">
                · lic. {{ entry.detail.athlete.licenceId }}
              </template>
            </span>
          </th>
          <td class="text-fg-muted px-2.5 py-2.5 text-[0.8125rem] uppercase">
            {{ entry.detail.club || PLACEHOLDER }}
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
