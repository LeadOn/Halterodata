<script setup lang="ts">
import type {SortDirection} from "~/lib/utils/sort";

/**
 * Libellé cliquable d'un en-tête de colonne triable. Le `<th>` parent porte
 * `aria-sort` ; le bouton garde le libellé de la colonne comme nom, et
 * l'icône montre le sens (ou une double flèche discrète au repos).
 */
const props = withDefaults(
  defineProps<{
    direction: SortDirection | null;
    /** Côté de l'icône : à gauche pour une colonne alignée à droite. */
    iconSide?: "start" | "end";
  }>(),
  {iconSide: "end"},
);

defineEmits<{click: []}>();

const icon = computed(() => {
  if (props.direction === "asc") return "arrow-up" as const;
  if (props.direction === "desc") return "arrow-down" as const;
  return "chevrons-up-down" as const;
});
</script>

<template>
  <button
    type="button"
    :class="[
      'hover:text-link inline-flex cursor-pointer items-center gap-1 tracking-[inherit] whitespace-nowrap uppercase transition-colors duration-150',
      iconSide === 'start' ? 'flex-row-reverse' : undefined,
      direction ? 'text-link' : undefined,
    ]"
    @click="$emit('click')">
    <slot />
    <UiIcon :name="icon" :class="direction ? undefined : 'opacity-40'" />
  </button>
</template>
