<script setup lang="ts">
import {PLACEHOLDER} from "~/lib/utils/format";
import {getMedal} from "~/lib/utils/results";
import type {Medal} from "~/lib/utils/results";

/** Rang d'un classement : pastille de médaille sur le podium, chiffre sinon. */
const props = defineProps<{rank: number | null}>();

const MEDAL_CLASSES: Record<Medal, string> = {
  gold: "bg-medal-gold",
  silver: "bg-medal-silver",
  bronze: "bg-medal-bronze",
};

const medalClass = computed(() => {
  const medal = getMedal(props.rank);
  return medal ? MEDAL_CLASSES[medal] : null;
});
</script>

<template>
  <span
    v-if="medalClass"
    :class="[
      'font-condensed text-navy inline-flex size-7 items-center justify-center rounded-full text-base font-bold',
      medalClass,
    ]">
    {{ rank }}
  </span>
  <span
    v-else
    class="font-condensed text-fg-muted text-base font-bold tabular-nums">
    {{ rank ?? PLACEHOLDER }}
  </span>
</template>
