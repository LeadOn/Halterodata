<script setup lang="ts">
import {getStatusLabel, isInProgress} from "~/lib/utils/competition";

/**
 * État d'une compétition en texte. Seul « En cours » ressort, en rouge avec
 * sa pastille ; les autres états restent dans la couleur du texte voisin.
 */
const props = withDefaults(defineProps<{state: number; onNavy?: boolean}>(), {
  onNavy: false,
});

const live = computed(() => isInProgress(props.state));
</script>

<template>
  <span
    :class="[
      'inline-flex items-center gap-2 whitespace-nowrap',
      live ? 'font-semibold' : undefined,
      live ? (onNavy ? 'text-on-navy-accent' : 'text-accent') : undefined,
    ]">
    <span
      v-if="live"
      class="bg-primary size-2 rounded-full"
      aria-hidden="true" />
    {{ getStatusLabel(state) }}
  </span>
</template>
