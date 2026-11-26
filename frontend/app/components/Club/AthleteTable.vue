<script setup lang="ts">
import {toPercent} from "~/lib/utils/athleteResults";
import {formatCategory, formatSex, getAge} from "~/lib/utils/category";
import type {RankedClubAthlete} from "~/lib/utils/club";
import {PLACEHOLDER, formatScore} from "~/lib/utils/format";

/** Athlètes d'un club classés par meilleur IWF ; chaque nom mène à sa fiche. */
defineProps<{athletes: RankedClubAthlete[]}>();

// Âge à l'année près, d'après l'année en cours (voir `getAge`).
const currentYear = new Date().getFullYear();

function formatAge(birthYear: number | null): string {
  const age = getAge(birthYear, currentYear);
  return age === null ? PLACEHOLDER : `${age} ans`;
}

function formatSuccess({entry}: RankedClubAthlete): string {
  const percent = toPercent({
    made: entry.success.snatchMade + entry.success.cjMade,
    attempted: entry.success.snatchAttempted + entry.success.cjAttempted,
  });
  return percent === null ? PLACEHOLDER : `${percent} %`;
}

const TH_CLASS =
  "bg-sunken text-fg-strong px-2.5 py-3 text-[0.6875rem] font-semibold tracking-wider uppercase";
const NUMBER_CELL =
  "font-condensed px-2.5 py-2.5 text-right text-[1.0625rem] font-bold tabular-nums";
</script>

<template>
  <div class="overflow-x-auto">
    <table class="w-full min-w-240 border-collapse text-sm">
      <thead>
        <tr class="border-line border-b">
          <th scope="col" :class="[TH_CLASS, 'w-12 pl-5 text-center']">
            <span aria-hidden="true">#</span>
            <span class="sr-only">Rang</span>
          </th>
          <th scope="col" :class="[TH_CLASS, 'text-left']">Athlète</th>
          <th scope="col" :class="[TH_CLASS, 'text-left']">Sexe</th>
          <th scope="col" :class="[TH_CLASS, 'text-right']">Âge</th>
          <th scope="col" :class="[TH_CLASS, 'text-left']">Catégorie</th>
          <th
            scope="col"
            :class="[TH_CLASS, 'border-line border-l text-right']">
            Arraché
          </th>
          <th scope="col" :class="[TH_CLASS, 'text-right']">Ép.-jeté</th>
          <th scope="col" :class="[TH_CLASS, 'text-right']">Total</th>
          <th
            scope="col"
            aria-sort="descending"
            :class="[TH_CLASS, 'text-accent text-right']">
            IWF
          </th>
          <th scope="col" :class="[TH_CLASS, 'text-right']">Réussite</th>
          <th scope="col" :class="[TH_CLASS, 'pr-5 text-right']">Compét.</th>
        </tr>
      </thead>
      <tbody>
        <tr
          v-for="row in athletes"
          :key="row.entry.athlete.id"
          class="border-line hover:bg-sunken border-b transition-colors duration-150 last:border-b-0">
          <td class="py-2.5 pr-2.5 pl-5 text-center">
            <UiRankBadge :rank="row.rank" />
          </td>
          <th scope="row" class="min-w-52 px-2.5 py-2.5 text-left font-normal">
            <NuxtLink
              :to="`/athlete/${row.entry.athlete.id}`"
              class="text-fg-strong hover:text-link font-bold underline-offset-4 hover:underline">
              {{ row.entry.athlete.fullName ?? PLACEHOLDER }}
            </NuxtLink>
            <span
              class="font-condensed text-fg-muted block text-sm font-medium tabular-nums">
              lic. {{ row.entry.athlete.licenceId }}
            </span>
          </th>
          <td class="text-fg-muted px-2.5 py-2.5">
            {{ formatSex(row.entry.sex) }}
          </td>
          <td
            class="font-condensed px-2.5 py-2.5 text-right text-base font-medium tabular-nums">
            {{ formatAge(row.entry.athlete.birthYear) }}
          </td>
          <td class="px-2.5 py-2.5">
            <span v-if="row.entry.category" class="whitespace-nowrap">
              <UiBadge>{{ formatCategory(row.entry.category) }}</UiBadge>
            </span>
            <template v-else>{{ PLACEHOLDER }}</template>
          </td>
          <td :class="[NUMBER_CELL, 'border-line border-l']">
            {{ formatScore(row.entry.bestSnatch) }}
          </td>
          <td :class="NUMBER_CELL">{{ formatScore(row.entry.bestCj) }}</td>
          <td :class="[NUMBER_CELL, 'text-fg-strong text-xl']">
            {{ formatScore(row.entry.bestTotal) }}
          </td>
          <td :class="[NUMBER_CELL, 'text-accent text-xl']">
            {{ formatScore(row.entry.bestIwf) }}
          </td>
          <td :class="[NUMBER_CELL, 'font-medium']">
            {{ formatSuccess(row) }}
          </td>
          <td :class="[NUMBER_CELL, 'text-fg-muted pr-5 font-medium']">
            {{ row.entry.competitions }}
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
