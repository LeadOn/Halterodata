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
      class="bg-sunken text-fg-strong flex size-14 items-center justify-center rounded-2xl">
      <UiIcon name="inbox" size="lg" />
    </div>
    <p
      class="font-display text-fg-strong mt-5 text-lg font-extrabold tracking-tight uppercase">
      {{ title }}
    </p>
    <p v-if="description" class="text-fg-muted mt-2 max-w-sm text-sm">
      {{ description }}
    </p>
    <slot />
  </div>
</template>
