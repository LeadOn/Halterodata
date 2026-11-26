<script setup lang="ts">
/**
 * Logo Halterodata : monogramme « H » en forme de barre chargée (disque bleu,
 * disque rouge) et logotype. Toujours posé sur un fond marine.
 */
withDefaults(
  defineProps<{
    /** `mark` : monogramme seul. `full` : monogramme et logotype. */
    variant?: "mark" | "full";
    size?: "sm" | "md";
  }>(),
  {variant: "full", size: "md"},
);
</script>

<template>
  <span class="text-on-navy inline-flex items-center gap-3">
    <svg
      :class="size === 'sm' ? 'size-8' : 'size-9'"
      viewBox="0 0 64 64"
      aria-hidden="true">
      <rect width="64" height="64" rx="16" class="fill-navy-raised" />
      <rect x="5" y="29" width="54" height="6" rx="2" class="fill-white" />
      <rect
        x="13"
        y="11"
        width="11"
        height="42"
        rx="3"
        class="fill-tricolor-blue" />
      <rect
        x="40"
        y="11"
        width="11"
        height="42"
        rx="3"
        class="fill-tricolor-red" />
      <rect x="25" y="24" width="3" height="16" rx="1" class="fill-white" />
      <rect x="36" y="24" width="3" height="16" rx="1" class="fill-white" />
    </svg>
    <span
      v-if="variant === 'full'"
      :class="[
        'font-display font-extrabold tracking-tight uppercase',
        size === 'sm' ? 'text-sm' : 'text-base sm:text-lg',
      ]">
      Haltero<span class="text-on-navy-accent">data</span>
    </span>
  </span>
</template>
