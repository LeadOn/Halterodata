<script setup lang="ts">
/** Surface de contenu : fond, bordure fine, sans ombre. */
withDefaults(defineProps<{padded?: boolean}>(), {padded: true});
</script>

<template>
  <div
    :class="[
      'border-line bg-surface rounded-xl border',
      padded ? 'p-5 sm:p-6' : undefined,
    ]">
    <slot />
  </div>
</template>
