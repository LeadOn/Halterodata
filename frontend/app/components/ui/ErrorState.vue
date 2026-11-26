<script setup lang="ts">
withDefaults(
  defineProps<{
    message: string;
    retryLabel?: string;
  }>(),
  {retryLabel: "Réessayer"},
);

defineEmits<{retry: []}>();
</script>

<template>
  <div
    class="border-danger/30 bg-surface mb-6 flex flex-col gap-3 rounded-2xl border p-4 sm:flex-row sm:items-center sm:p-5"
    role="alert">
    <div class="flex flex-1 items-start gap-3">
      <UiIcon name="alert-circle" size="md" class="text-danger" />
      <p class="text-fg text-sm font-medium">{{ message }}</p>
    </div>
    <UiButton variant="secondary" size="sm" @click="$emit('retry')">
      {{ retryLabel }}
    </UiButton>
  </div>
</template>
