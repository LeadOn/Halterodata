<script setup lang="ts" generic="T extends string | number | null">
/**
 * Choix exclusif en pilules (saison, mesure, sexe…). Chaque pilule est un
 * bouton `aria-pressed` : l'état choisi ne passe pas que par la couleur. La
 * pilule choisie est à l'encre : le rouge reste au direct et aux actions.
 */
defineProps<{
  /** Nom du groupe pour les lecteurs d'écran. */
  label: string;
  options: {label: string; value: T}[];
  modelValue: T;
}>();

defineEmits<{"update:modelValue": [value: T]}>();
</script>

<template>
  <div role="group" :aria-label="label" class="flex flex-wrap gap-1.5">
    <button
      v-for="option in options"
      :key="String(option.value)"
      type="button"
      :aria-pressed="option.value === modelValue"
      :class="[
        'h-10 cursor-pointer rounded-full px-4 text-sm font-semibold transition-colors duration-150',
        option.value === modelValue
          ? 'bg-fg text-canvas'
          : 'bg-sunken text-fg-strong hover:bg-line',
      ]"
      @click="$emit('update:modelValue', option.value)">
      {{ option.label }}
    </button>
  </div>
</template>
