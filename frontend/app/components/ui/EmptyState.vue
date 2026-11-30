<script setup lang="ts">
withDefaults(
  defineProps<{
    title: string;
    description?: string;
  }>(),
  {description: undefined},
);
</script>

<template>
  <div class="flex flex-col items-center px-4 py-16 text-center">
    <div
      class="bg-sunken text-fg-muted flex size-12 items-center justify-center rounded-xl">
      <UiIcon name="inbox" size="lg" />
    </div>
    <p class="text-fg-strong mt-4 text-lg font-bold text-balance">
      {{ title }}
    </p>
    <p v-if="description" class="text-fg-muted mt-2 max-w-sm text-sm">
      {{ description }}
    </p>
    <slot />
  </div>
</template>
