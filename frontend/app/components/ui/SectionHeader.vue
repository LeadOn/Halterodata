<script setup lang="ts">
/** Titre de section, en capitales condensées, et sa légende facultative. */
withDefaults(
  defineProps<{
    title: string;
    description?: string;
  }>(),
  {description: undefined},
);
</script>

<template>
  <div class="mb-5 flex flex-wrap items-end justify-between gap-x-6 gap-y-3">
    <div>
      <h2
        class="font-condensed text-fg-strong text-[1.75rem] leading-none font-bold tracking-[0.01em] uppercase sm:text-[2rem]">
        {{ title }}
      </h2>
      <p v-if="description" class="text-fg-muted mt-2 max-w-2xl text-sm">
        {{ description }}
      </p>
    </div>
    <slot />
  </div>
</template>
