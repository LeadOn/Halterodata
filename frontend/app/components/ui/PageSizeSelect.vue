<script setup lang="ts">
const size = defineModel<number>({required: true});

withDefaults(defineProps<{options?: number[]}>(), {
  options: () => [5, 10, 20, 50],
});
</script>

<template>
  <label class="flex shrink-0 items-center gap-2">
    <span class="text-fg-muted text-sm whitespace-nowrap">Par page</span>
    <select
      v-model.number="size"
      class="border-line-strong bg-surface text-fg focus-visible:border-link font-condensed h-11 cursor-pointer rounded-full border px-4 text-base font-semibold tabular-nums transition-colors duration-150">
      <option v-for="option in options" :key="option" :value="option">
        {{ option }}
      </option>
    </select>
  </label>
</template>
