<script setup lang="ts">
withDefaults(defineProps<{label?: string}>(), {label: "Chargement…"});
</script>

<template>
  <div
    class="flex flex-col items-center justify-center gap-3 px-4 py-16"
    role="status">
    <div
      class="border-line border-t-primary size-9 animate-spin rounded-full border-[3px]"
      aria-hidden="true" />
    <p class="text-fg-muted text-sm">{{ label }}</p>
  </div>
</template>
