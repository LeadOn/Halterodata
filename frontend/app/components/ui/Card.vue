<script setup lang="ts">
/** Surface de contenu : fond, bordure fine, grands rayons, sans ombre. */
withDefaults(defineProps<{padded?: boolean}>(), {padded: true});
</script>

<template>
  <div
    :class="[
      'border-line bg-surface rounded-3xl border',
      padded ? 'p-5 sm:p-7' : undefined,
    ]">
    <slot />
  </div>
</template>
