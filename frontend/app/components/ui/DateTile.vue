<script setup lang="ts">
import {getDateParts} from "~/lib/utils/competition";

/**
 * Colonne de date d'une liste groupée par mois : le jour en grand, le jour
 * de la semaine dessous. Le mois et l'année sont portés par l'intitulé du
 * groupe ; l'infobulle et le texte masqué donnent la date complète.
 */
const props = defineProps<{date: string | null}>();

const parts = computed(() => getDateParts(props.date));
</script>

<template>
  <span class="font-condensed flex w-10 shrink-0 flex-col items-center">
    <template v-if="parts">
      <span
        class="text-fg-strong text-[1.75rem] leading-none font-bold tabular-nums">
        {{ parts.day }}
      </span>
      <span class="text-fg-muted text-xs font-semibold tracking-wide uppercase">
        {{ parts.weekday }}
      </span>
      <span class="sr-only">{{ parts.month }} {{ parts.year }}</span>
    </template>
    <span v-else class="text-fg-muted text-xl font-bold">—</span>
  </span>
</template>
