<script setup lang="ts">
import type {AthleteResultDto} from "~/lib/types/AthleteResult";
import {
  LIFTS,
  formatLift,
  getBest,
  getSeasonBests,
} from "~/lib/utils/athleteResults";
import type {Lift} from "~/lib/utils/athleteResults";
import {buildHoverBands, buildLineChart} from "~/lib/utils/chart";
import type {ChartBox} from "~/lib/utils/chart";
import {PLACEHOLDER} from "~/lib/utils/format";
import {formatSeason, formatSeasonShort} from "~/lib/utils/season";

/** Meilleure performance de chaque saison, en courbe et en tableau. */
const props = defineProps<{results: AthleteResultDto[]}>();

const BOX: ChartBox = {
  width: 640,
  height: 260,
  left: 44,
  right: 20,
  top: 16,
  bottom: 32,
};

const lift = ref<Lift>("total");
const liftOptions = LIFTS.map(({key, label}) => ({
  label: key === "iwf" ? "IWF" : label,
  value: key,
}));
const liftLabel = computed(
  () => LIFTS.find(({key}) => key === lift.value)?.label ?? "",
);

const seasons = computed(() => getSeasonBests(props.results));

const chart = computed(() =>
  buildLineChart(
    seasons.value.map((entry) => ({
      label: formatSeasonShort(entry.season.name),
      value: entry.bests[lift.value],
    })),
    BOX,
  ),
);

const known = computed(() =>
  seasons.value.filter((entry) => entry.bests[lift.value] !== null),
);

/** Points du graphique avec leur saison : `known` suit l'ordre des points. */
const hoverPoints = computed(() => {
  const bands = buildHoverBands(
    chart.value.points.map((point) => point.x),
    BOX,
  );
  return chart.value.points.flatMap((point, index) => {
    const entry = known.value[index];
    const band = bands[index];
    if (!entry || !band) return [];
    const title = `Saison ${formatSeason(entry.season.name)}`;
    const value = formatLift(point.value, lift.value);
    return [
      {
        point,
        band,
        title,
        value,
        detail: `${entry.competitions} compétition(s)`,
        label: `${title} : ${value}`,
      },
    ];
  });
});

/** Point survolé ou focalisé, `null` sans survol. */
const activeIndex = ref<number | null>(null);
const active = computed(() =>
  activeIndex.value === null ? null : hoverPoints.value[activeIndex.value],
);

watch(lift, () => {
  activeIndex.value = null;
});

const summary = computed(() => {
  const first = known.value[0];
  const best = [...known.value].sort(
    (a, b) => (b.bests[lift.value] ?? 0) - (a.bests[lift.value] ?? 0),
  )[0];
  if (!first || !best) return "Aucune performance par saison.";
  return `${liftLabel.value} : ${formatLift(first.bests[lift.value], lift.value)} en ${formatSeason(first.season.name)}, meilleure saison ${formatSeason(best.season.name)} avec ${formatLift(best.bests[lift.value], lift.value)}.`;
});

const highlights = computed(() => {
  const first = known.value[0];
  const last = known.value.at(-1);
  const best = [...known.value].sort(
    (a, b) => (b.bests[lift.value] ?? 0) - (a.bests[lift.value] ?? 0),
  )[0];
  const gain =
    first && last && known.value.length > 1
      ? (last.bests[lift.value] ?? 0) - (first.bests[lift.value] ?? 0)
      : null;
  const snatch = getBest(props.results, "snatch");
  const cj = getBest(props.results, "cj");
  return [
    {
      label: "Évolution",
      value:
        gain === null
          ? PLACEHOLDER
          : `${gain >= 0 ? "+" : "−"}${formatLift(Math.abs(gain), lift.value)}`,
      detail:
        first && last
          ? `De ${formatSeason(first.season.name)} à ${formatSeason(last.season.name)}`
          : "Une seule saison",
      emphasis: false,
    },
    {
      label: "Meilleure saison",
      value: best ? formatSeason(best.season.name) : PLACEHOLDER,
      detail: best ? `${best.competitions} compétition(s)` : undefined,
      emphasis: false,
    },
    {
      label: "Arraché / épaulé-jeté",
      value:
        snatch && cj
          ? `${Math.round((snatch.value / cj.value) * 100)} %`
          : PLACEHOLDER,
      detail:
        snatch && cj ? `Records : ${snatch.value} / ${cj.value} kg` : undefined,
      emphasis: true,
    },
  ];
});
</script>

<template>
  <div>
    <UiSectionHeader title="Sa" accent="progression">
      <UiPillGroup
        v-model="lift"
        label="Mesure affichée"
        :options="liftOptions" />
    </UiSectionHeader>

    <UiEmptyState
      v-if="chart.points.length === 0"
      title="Pas encore de performance par saison." />

    <div v-else class="grid gap-4 lg:grid-cols-[minmax(0,3fr)_minmax(0,1fr)]">
      <UiCard>
        <figure class="m-0">
          <figcaption class="text-fg-muted text-sm">
            <span class="font-condensed text-fg-strong font-semibold uppercase">
              {{ liftLabel }}
            </span>
            · meilleure performance de chaque saison
          </figcaption>
          <div class="relative mt-3">
            <svg
              :viewBox="`0 0 ${BOX.width} ${BOX.height}`"
              role="group"
              :aria-label="summary"
              class="block w-full overflow-visible">
              <g v-for="tick in chart.yTicks" :key="tick.label">
                <line
                  :x1="BOX.left"
                  :x2="BOX.width - BOX.right"
                  :y1="tick.position"
                  :y2="tick.position"
                  class="stroke-line" />
                <text
                  :x="BOX.left - 8"
                  :y="tick.position + 4"
                  text-anchor="end"
                  class="fill-fg-muted font-condensed text-[13px]">
                  {{ tick.label }}
                </text>
              </g>
              <text
                v-for="point in chart.points"
                :key="`label-${point.label}`"
                :x="point.x"
                :y="BOX.height - 8"
                text-anchor="middle"
                class="fill-fg-muted font-condensed text-[13px]">
                {{ point.label }}
              </text>
              <line
                v-if="active"
                :x1="active.point.x"
                :x2="active.point.x"
                :y1="BOX.top"
                :y2="BOX.height - BOX.bottom"
                class="stroke-line-strong"
                stroke-dasharray="4 4" />
              <path
                :d="chart.path"
                fill="none"
                class="stroke-primary"
                stroke-width="3"
                stroke-linejoin="round"
                stroke-linecap="round" />
              <circle
                v-for="(point, index) in chart.points"
                :key="`point-${point.label}`"
                :cx="point.x"
                :cy="point.y"
                :r="activeIndex === index ? 8 : 5.5"
                :class="[
                  'stroke-primary transition-[r] duration-150',
                  activeIndex === index ? 'fill-primary' : 'fill-surface',
                ]"
                stroke-width="3" />
              <rect
                v-for="(entry, index) in hoverPoints"
                :key="`hover-${entry.point.label}`"
                :x="entry.band.x"
                :y="BOX.top"
                :width="entry.band.width"
                :height="BOX.height - BOX.top - BOX.bottom"
                fill="transparent"
                tabindex="0"
                role="img"
                :aria-label="entry.label"
                class="cursor-crosshair outline-none"
                @pointerenter="activeIndex = index"
                @pointerleave="activeIndex = null"
                @focus="activeIndex = index"
                @blur="activeIndex = null" />
            </svg>
            <UiChartTooltip
              v-if="active"
              :x="active.point.x"
              :y="active.point.y"
              :width="BOX.width"
              :height="BOX.height"
              :title="active.title"
              :value="active.value"
              :detail="active.detail" />
          </div>
          <details class="mt-3 text-sm">
            <summary
              class="text-link cursor-pointer font-semibold underline-offset-4 hover:underline">
              Voir les valeurs en tableau
            </summary>
            <table class="mt-3 w-full border-collapse">
              <thead>
                <tr class="text-fg-muted border-line border-b text-left">
                  <th scope="col" class="py-2 font-semibold">Saison</th>
                  <th scope="col" class="py-2 text-right font-semibold">
                    Compétitions
                  </th>
                  <th
                    v-for="entry in LIFTS"
                    :key="entry.key"
                    scope="col"
                    class="py-2 text-right font-semibold">
                    {{ entry.label }}
                  </th>
                </tr>
              </thead>
              <tbody>
                <tr
                  v-for="entry in seasons"
                  :key="entry.season.id"
                  class="border-line border-b last:border-b-0">
                  <th scope="row" class="py-2 text-left font-semibold">
                    {{ formatSeason(entry.season.name) }}
                  </th>
                  <td class="font-condensed py-2 text-right tabular-nums">
                    {{ entry.competitions }}
                  </td>
                  <td
                    v-for="item in LIFTS"
                    :key="item.key"
                    class="font-condensed py-2 text-right tabular-nums">
                    {{ formatLift(entry.bests[item.key], item.key) }}
                  </td>
                </tr>
              </tbody>
            </table>
          </details>
        </figure>
      </UiCard>
      <div class="grid gap-3 sm:grid-cols-3 lg:grid-cols-1">
        <UiStat
          v-for="item in highlights"
          :key="item.label"
          :label="item.label"
          :value="item.value"
          :detail="item.detail"
          :emphasis="item.emphasis" />
      </div>
    </div>
  </div>
</template>
