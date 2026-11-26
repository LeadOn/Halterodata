<script setup lang="ts">
/** Indicateur chiffré : libellé, valeur principale, précision facultative. */
withDefaults(
  defineProps<{
    label: string;
    value: string;
    detail?: string;
    /** Met la valeur en avant (total) : aplat rouge. */
    emphasis?: boolean;
  }>(),
  {detail: undefined, emphasis: false},
);
</script>

<template>
  <div
    :class="[
      'rounded-2xl border p-4',
      emphasis
        ? 'bg-primary text-on-primary border-transparent'
        : 'border-line bg-surface',
    ]">
    <p
      :class="[
        'font-condensed text-[0.8125rem] font-semibold tracking-wide uppercase',
        emphasis ? undefined : 'text-fg-muted',
      ]">
      {{ label }}
    </p>
    <p class="font-condensed mt-1 text-4xl leading-none font-bold tabular-nums">
      {{ value }}
    </p>
    <p
      v-if="detail"
      :class="[
        'font-condensed mt-2 text-sm font-medium tabular-nums',
        emphasis ? undefined : 'text-fg-muted',
      ]">
      {{ detail }}
    </p>
  </div>
</template>
