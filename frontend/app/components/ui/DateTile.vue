<script setup lang="ts">
import {getDateParts} from "~/lib/utils/competition";

/** Tuile de date « 22 nov. 2026 ». Rouge pour une compétition en cours. */
const props = withDefaults(
  defineProps<{date: string | null; live?: boolean}>(),
  {live: false},
);

const parts = computed(() => getDateParts(props.date));
</script>

<template>
  <div
    :class="[
      'flex h-19 w-16 shrink-0 flex-col items-center justify-center rounded-2xl',
      live ? 'bg-primary text-on-primary' : 'bg-sunken text-fg-strong',
    ]">
    <template v-if="parts">
      <span class="font-condensed text-3xl leading-none font-bold tabular-nums">
        {{ parts.day }}
      </span>
      <span
        :class="[
          'font-condensed text-xs font-semibold tracking-wide uppercase',
          live ? undefined : 'text-fg-muted',
        ]">
        {{ parts.month }}
      </span>
      <span
        :class="[
          'font-condensed text-[0.6875rem] font-medium tabular-nums',
          live ? undefined : 'text-fg-muted',
        ]">
        {{ parts.year }}
      </span>
    </template>
    <span v-else class="font-condensed text-xl font-bold">—</span>
  </div>
</template>
