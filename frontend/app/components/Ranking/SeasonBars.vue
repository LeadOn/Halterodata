<script setup lang="ts">
import type {SeasonCountDto} from "~/lib/types/SiteStats";
import {buildBarChart} from "~/lib/utils/chart";
import type {ChartBox} from "~/lib/utils/chart";
import {formatInteger} from "~/lib/utils/format";
import {formatSeason, formatSeasonShort} from "~/lib/utils/season";

/** Nombre de compétitions par saison, en barres ; la dernière est en cours. */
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
</script>

<template>
  <svg
    :viewBox="`0 0 ${BOX.width} ${BOX.height}`"
    role="img"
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
        :class="
          index === chart.bars.length - 1
            ? 'fill-primary'
            : 'fill-tricolor-blue'
        " />
      <text
        :x="bar.x + bar.width / 2"
        :y="BOX.height - 8"
        text-anchor="middle"
        class="fill-fg-muted font-condensed text-[13px]">
        {{ bar.label }}
      </text>
    </g>
  </svg>
</template>
