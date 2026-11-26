<script setup lang="ts">
/**
 * Bulle de valeur d'un graphique SVG, posée en HTML au-dessus du tracé. Les
 * coordonnées sont celles du `viewBox` : la bulle suit le graphique quand il
 * change de taille. Décorative pour les lecteurs d'écran : l'élément survolé
 * ou focalisé porte déjà la valeur dans son `aria-label`.
 */
const props = defineProps<{
  /** Point visé, en unités du `viewBox`. */
  x: number;
  y: number;
  /** Dimensions du `viewBox`. */
  width: number;
  height: number;
  title: string;
  value: string;
  detail?: string;
}>();

const position = computed(() => {
  const left = (props.x / props.width) * 100;
  const top = (props.y / props.height) * 100;
  // Près d'un bord, la bulle se décale vers l'intérieur ; près du haut, elle
  // passe sous le point.
  const shiftX = left < 15 ? "0%" : left > 85 ? "-100%" : "-50%";
  const shiftY = top < 30 ? "14px" : "calc(-100% - 14px)";
  return {
    left: `${left}%`,
    top: `${top}%`,
    transform: `translate(${shiftX}, ${shiftY})`,
  };
});
</script>

<template>
  <div
    aria-hidden="true"
    :style="position"
    class="bg-navy text-on-navy border-on-navy/15 pointer-events-none absolute z-10 rounded-xl border px-3 py-2 text-left whitespace-nowrap">
    <p class="text-on-navy-muted text-xs font-semibold">{{ title }}</p>
    <p class="font-condensed text-xl leading-tight font-bold tabular-nums">
      {{ value }}
    </p>
    <p v-if="detail" class="text-on-navy-muted text-xs">{{ detail }}</p>
  </div>
</template>
