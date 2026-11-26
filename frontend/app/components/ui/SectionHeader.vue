<script setup lang="ts">
/**
 * Titre de section en deux tons : `title` en marine, `accent` en rouge
 * (« Les dernières » + « compétitions »).
 */
withDefaults(
  defineProps<{
    title: string;
    accent?: string;
    description?: string;
  }>(),
  {accent: undefined, description: undefined},
);
</script>

<template>
  <div class="mb-6 flex flex-wrap items-end justify-between gap-x-6 gap-y-3">
    <div>
      <h2
        class="font-display text-fg-strong text-2xl font-extrabold tracking-tight uppercase sm:text-3xl">
        {{ title }}
        <span v-if="accent" class="text-accent">{{ accent }}</span>
      </h2>
      <p v-if="description" class="text-fg-muted mt-2 text-sm">
        {{ description }}
      </p>
    </div>
    <slot />
  </div>
</template>
