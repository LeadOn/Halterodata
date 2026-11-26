<script setup lang="ts">
import type {AthleteResultDto} from "~/lib/types/AthleteResult";
import {
  compareSeasonToRecords,
  formatLift,
  getSeasons,
} from "~/lib/utils/athleteResults";
import type {Best} from "~/lib/utils/athleteResults";
import {formatCompetitionDate} from "~/lib/utils/competition";
import {PLACEHOLDER} from "~/lib/utils/format";
import {formatSeason} from "~/lib/utils/season";

/** Meilleur de la saison face au record personnel, mouvement par mouvement. */
const props = defineProps<{results: AthleteResultDto[]}>();

/** Saisons proposées : les trois plus récentes. */
const SEASON_CHOICES = 3;

const seasons = computed(() => getSeasons(props.results));
const selected = ref<number | null>(null);
const seasonId = computed(() => selected.value ?? seasons.value[0]?.id ?? null);
const seasonOptions = computed(() =>
  seasons.value
    .slice(0, SEASON_CHOICES)
    .map((season) => ({label: formatSeason(season.name), value: season.id})),
);

const rows = computed(() =>
  seasonId.value === null
    ? []
    : compareSeasonToRecords(props.results, seasonId.value),
);

function describe(best: Best | null): string {
  if (!best) return "Aucune performance";
  const name = best.result.competitionName ?? "Compétition";
  return `${name}, ${formatCompetitionDate(best.result.date)}`;
}

function gap(row: (typeof rows.value)[number]): string {
  if (!row.season || !row.record) return PLACEHOLDER;
  return `−${formatLift(row.record.value - row.season.value, row.lift.key)}`;
}
</script>

<template>
  <div>
    <UiSectionHeader title="Saison vs" accent="records">
      <UiPillGroup
        v-if="seasonOptions.length > 1"
        :model-value="seasonId"
        label="Saison comparée aux records"
        :options="seasonOptions"
        @update:model-value="selected = $event" />
    </UiSectionHeader>

    <UiEmptyState
      v-if="rows.length === 0"
      title="Aucun résultat rattaché à une saison pour cet athlète." />

    <UiCard v-else :padded="false" class="overflow-hidden">
      <div class="overflow-x-auto">
        <table class="w-full min-w-180 border-collapse text-sm">
          <thead>
            <tr
              class="bg-sunken text-fg-strong border-line border-b text-left text-[0.6875rem] font-semibold tracking-wider uppercase">
              <th scope="col" class="py-3 pr-2.5 pl-5">Mouvement</th>
              <th scope="col" class="px-2.5 py-3">Meilleur de la saison</th>
              <th scope="col" class="px-2.5 py-3">Record personnel</th>
              <th scope="col" class="px-2.5 py-3 text-right">Écart</th>
              <th scope="col" class="py-3 pr-5 pl-2.5">Part du record</th>
            </tr>
          </thead>
          <tbody>
            <tr
              v-for="row in rows"
              :key="row.lift.key"
              class="border-line border-b last:border-b-0">
              <th
                scope="row"
                class="font-display text-fg-strong py-4 pr-2.5 pl-5 text-left text-sm font-extrabold tracking-tight uppercase">
                {{ row.lift.label }}
              </th>
              <td class="px-2.5 py-4">
                <span
                  class="font-condensed text-fg-strong block text-3xl leading-none font-bold tabular-nums">
                  {{ formatLift(row.season?.value ?? null, row.lift.key) }}
                </span>
                <span class="text-fg-muted mt-1 block text-xs">
                  {{ describe(row.season) }}
                </span>
              </td>
              <td class="px-2.5 py-4">
                <span
                  class="font-condensed text-fg-strong block text-3xl leading-none font-bold tabular-nums">
                  {{ formatLift(row.record?.value ?? null, row.lift.key) }}
                </span>
                <span class="text-fg-muted mt-1 block text-xs">
                  {{ describe(row.record) }}
                </span>
              </td>
              <td class="px-2.5 py-4 text-right">
                <UiBadge v-if="row.isRecord" variant="primary">Record</UiBadge>
                <span
                  v-else
                  class="font-condensed text-fg-muted text-xl font-bold tabular-nums">
                  {{ gap(row) }}
                </span>
              </td>
              <td class="py-4 pr-5 pl-2.5">
                <div class="flex items-center gap-3">
                  <div
                    class="bg-sunken h-2.5 flex-1 overflow-hidden rounded-full"
                    aria-hidden="true">
                    <div
                      :class="[
                        'h-full rounded-full',
                        row.isRecord ? 'bg-primary' : 'bg-tricolor-blue',
                      ]"
                      :style="{width: `${row.percent ?? 0}%`}" />
                  </div>
                  <span
                    class="font-condensed text-fg-strong w-14 text-right text-lg font-bold tabular-nums">
                    {{
                      row.percent === null ? PLACEHOLDER : `${row.percent} %`
                    }}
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
