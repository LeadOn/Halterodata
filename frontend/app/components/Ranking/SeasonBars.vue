<script setup lang="ts">
import type {SeasonCountDto} from "~/lib/types/SiteStats";
import {buildBarChart, buildHoverBands} from "~/lib/utils/chart";
import type {ChartBox} from "~/lib/utils/chart";
import {formatInteger} from "~/lib/utils/format";
import {formatSeason, formatSeasonShort} from "~/lib/utils/season";

/**
 * Nombre de compétitions par saison, en barres ; la dernière est en cours. La
 * valeur d'une barre s'affiche au survol et au focus clavier.
 */
const props = defineProps<{entries: SeasonCountDto[]}>();

const BOX: ChartBox = {
  width: 640,
  height: 260,
  left: 44,
  right: 8,
  top: 16,
  bottom: 32,
};

const chart = computed(() =>
  buildBarChart(
    props.entries.map((entry) => ({
      label: formatSeasonShort(entry.season.name),
      value: entry.competitions,
    })),
    BOX,
  ),
);

const summary = computed(() =>
  props.entries
    .map(
      (entry) =>
        `${formatSeason(entry.season.name)} : ${formatInteger(entry.competitions)}`,
    )
    .join(", "),
);

/** Barres avec leur saison et leur zone de survol. */
const hoverBars = computed(() => {
  const bands = buildHoverBands(
    chart.value.bars.map((bar) => bar.x + bar.width / 2),
    BOX,
  );
  return chart.value.bars.flatMap((bar, index) => {
    const entry = props.entries[index];
    const band = bands[index];
    if (!entry || !band) return [];
    const title = `Saison ${formatSeason(entry.season.name)}`;
    const value = `${formatInteger(entry.competitions)} compétitions`;
    return [
      {
        bar,
        band,
        title,
        value,
        detail:
          index === chart.value.bars.length - 1 ? "Saison en cours" : undefined,
        label: `${title} : ${value}`,
      },
    ];
  });
});

const activeIndex = ref<number | null>(null);
const active = computed(() =>
  activeIndex.value === null ? null : hoverBars.value[activeIndex.value],
);
</script>

<template>
  <div class="relative">
    <svg
      :viewBox="`0 0 ${BOX.width} ${BOX.height}`"
      role="group"
      :aria-label="`Compétitions par saison. ${summary}.`"
      class="block w-full">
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
      <g v-for="(bar, index) in chart.bars" :key="bar.label">
        <rect
          :x="bar.x"
          :y="bar.y"
          :width="bar.width"
          :height="bar.height"
          rx="6"
          :class="[
            'transition-opacity duration-150',
            index === chart.bars.length - 1
              ? 'fill-primary'
              : 'fill-tricolor-blue',
            activeIndex !== null && activeIndex !== index
              ? 'opacity-40'
              : undefined,
          ]" />
        <text
          :x="bar.x + bar.width / 2"
          :y="BOX.height - 8"
          text-anchor="middle"
          class="fill-fg-muted font-condensed text-[13px]">
          {{ bar.label }}
        </text>
      </g>
      <rect
        v-for="(entry, index) in hoverBars"
        :key="`hover-${entry.bar.label}`"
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
      :x="active.bar.x + active.bar.width / 2"
      :y="active.bar.y"
      :width="BOX.width"
      :height="BOX.height"
      :title="active.title"
      :value="active.value"
      :detail="active.detail" />
  </div>
</template>
