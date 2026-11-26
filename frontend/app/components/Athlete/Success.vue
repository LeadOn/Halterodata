<script setup lang="ts">
import type {AthleteResultDto} from "~/lib/types/AthleteResult";
import {
  filterBySeason,
  getSeasons,
  getSuccessRates,
  toPercent,
} from "~/lib/utils/athleteResults";
import type {Rate} from "~/lib/utils/athleteResults";
import {PLACEHOLDER} from "~/lib/utils/format";
import {formatSeason} from "~/lib/utils/season";

/** Taux de réussite des essais, par mouvement et par essai. */
const props = defineProps<{results: AthleteResultDto[]}>();

/** Circonférence de l'anneau (rayon 44 du `viewBox` 104). */
const RING = 2 * Math.PI * 44;

const currentSeason = computed(() => getSeasons(props.results)[0] ?? null);
const period = ref<"career" | "season">("career");
const periodOptions = computed(() => [
  {label: "Carrière", value: "career" as const},
  ...(currentSeason.value
    ? [
        {
          label: `Saison ${formatSeason(currentSeason.value.name)}`,
          value: "season" as const,
        },
      ]
    : []),
]);

const rates = computed(() =>
  getSuccessRates(
    period.value === "season" && currentSeason.value
      ? filterBySeason(props.results, currentSeason.value.id)
      : props.results,
  ),
);

function describeRate(rate: Rate): string {
  return rate.attempted > 0
    ? `${rate.made} réussi(s) sur ${rate.attempted}`
    : "Aucun essai tenté";
}

function formatPercent(rate: Rate): string {
  const percent = toPercent(rate);
  return percent === null ? PLACEHOLDER : `${percent} %`;
}

const rings = computed(() => {
  const all: Rate = {
    made: rates.value.snatch.made + rates.value.cj.made,
    attempted: rates.value.snatch.attempted + rates.value.cj.attempted,
  };
  return [
    {label: "Arraché", rate: rates.value.snatch, strong: false},
    {label: "Épaulé-jeté", rate: rates.value.cj, strong: false},
    {label: "Tous mouvements", rate: all, strong: true},
  ].map((ring) => ({
    ...ring,
    dash: `${((toPercent(ring.rate) ?? 0) / 100) * RING} ${RING}`,
  }));
});

const ATTEMPT_LABELS = ["1er essai", "2e essai", "3e essai"];
</script>

<template>
  <div>
    <UiSectionHeader title="Taux de" accent="réussite">
      <UiPillGroup
        v-if="periodOptions.length > 1"
        v-model="period"
        label="Période"
        :options="periodOptions" />
    </UiSectionHeader>

    <div class="grid gap-4 md:grid-cols-3">
      <UiCard v-for="ring in rings" :key="ring.label">
        <div class="flex items-center gap-5">
          <svg
            viewBox="0 0 104 104"
            class="size-24 shrink-0 -rotate-90"
            aria-hidden="true">
            <circle
              cx="52"
              cy="52"
              r="44"
              fill="none"
              class="stroke-sunken"
              stroke-width="12" />
            <circle
              cx="52"
              cy="52"
              r="44"
              fill="none"
              :class="ring.strong ? 'stroke-primary' : 'stroke-tricolor-blue'"
              stroke-width="12"
              stroke-linecap="round"
              :stroke-dasharray="ring.dash" />
          </svg>
          <div>
            <p
              class="font-condensed text-fg-muted text-sm font-semibold tracking-wide uppercase">
              {{ ring.label }}
            </p>
            <p
              class="font-condensed text-fg-strong text-5xl leading-none font-bold tabular-nums">
              {{ formatPercent(ring.rate) }}
            </p>
            <p class="text-fg-muted mt-1 text-sm">
              {{ describeRate(ring.rate) }}
            </p>
          </div>
        </div>
      </UiCard>
    </div>

    <UiCard :padded="false" class="mt-4 overflow-hidden">
      <div class="overflow-x-auto">
        <table class="w-full min-w-140 border-collapse text-sm">
          <caption class="text-fg-muted px-5 pt-4 pb-2 text-left">
            <span class="font-condensed text-fg-strong font-semibold uppercase">
              Par essai
            </span>
            · essais réussis sur essais tentés
          </caption>
          <thead>
            <tr
              class="bg-sunken text-fg-strong border-line border-b text-left text-[0.6875rem] font-semibold tracking-wider uppercase">
              <th scope="col" class="py-3 pr-2.5 pl-5">Essai</th>
              <th scope="col" class="w-2/5 px-2.5 py-3">Arraché</th>
              <th scope="col" class="w-2/5 py-3 pr-5 pl-2.5">Épaulé-jeté</th>
            </tr>
          </thead>
          <tbody>
            <tr
              v-for="(attempt, index) in rates.byAttempt"
              :key="attempt.attempt"
              class="border-line border-b last:border-b-0">
              <th
                scope="row"
                class="text-fg-strong py-3.5 pr-2.5 pl-5 text-left font-bold">
                {{ ATTEMPT_LABELS[index] }}
              </th>
              <td
                v-for="rate in [attempt.snatch, attempt.cj]"
                :key="String(rate === attempt.snatch)"
                class="px-2.5 py-3.5 last:pr-5">
                <div class="flex items-center gap-3">
                  <span
                    class="font-condensed text-fg-strong w-16 text-xl font-bold whitespace-nowrap tabular-nums">
                    {{ formatPercent(rate) }}
                  </span>
                  <div
                    class="bg-sunken h-2.5 flex-1 overflow-hidden rounded-full"
                    aria-hidden="true">
                    <div
                      class="bg-tricolor-blue h-full rounded-full"
                      :style="{width: `${toPercent(rate) ?? 0}%`}" />
                  </div>
                  <span
                    class="font-condensed text-fg-muted w-14 text-right tabular-nums">
                    {{ rate.made }}/{{ rate.attempted }}
                  </span>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </UiCard>
  </div>
</template>
