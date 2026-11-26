<script setup lang="ts">
import type {AthleteDto} from "~/lib/types/AthleteDto";
import {getAthleteStats} from "~/lib/utils/athlete";
import {formatKg, formatScore} from "~/lib/utils/format";

/** Records personnels d'un athlète, avec sa dernière performance. */
const props = defineProps<{athlete: AthleteDto}>();

const stats = computed(() => getAthleteStats(props.athlete));

const tiles = computed(() => [
  {
    label: "Arraché",
    value: formatKg(stats.value.best.snatch),
    detail: `Dernier : ${formatKg(stats.value.last.snatch)}`,
    emphasis: false,
  },
  {
    label: "Épaulé-jeté",
    value: formatKg(stats.value.best.cj),
    detail: `Dernier : ${formatKg(stats.value.last.cj)}`,
    emphasis: false,
  },
  {
    label: "Total",
    value: formatKg(stats.value.best.total),
    detail: `Dernier : ${formatKg(stats.value.last.total)}`,
    emphasis: true,
  },
  {
    label: "Points IWF",
    value: formatScore(stats.value.best.iwf),
    detail: `Dernière pesée : ${formatKg(stats.value.last.bodyWeight)}`,
    emphasis: false,
  },
]);
</script>

<template>
  <div class="grid grid-cols-2 gap-3 lg:grid-cols-4">
    <UiStat
      v-for="tile in tiles"
      :key="tile.label"
      :label="tile.label"
      :value="tile.value"
      :detail="tile.detail"
      :emphasis="tile.emphasis" />
  </div>
</template>
