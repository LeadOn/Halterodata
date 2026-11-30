<script setup lang="ts">
/** Indicateur chiffré : libellé, valeur, précision facultative, sous un filet. */
withDefaults(
  defineProps<{
    label: string;
    value: string;
    detail?: string;
  }>(),
  {detail: undefined},
);
</script>

<template>
  <div class="border-line-strong border-t pt-3">
    <p class="text-fg-muted text-sm font-medium">{{ label }}</p>
    <p
      class="font-condensed text-fg-strong mt-1 text-4xl leading-none font-bold tabular-nums">
      {{ value }}
    </p>
    <p v-if="detail" class="text-fg-muted mt-1.5 text-sm tabular-nums">
      {{ detail }}
    </p>
  </div>
</template>
