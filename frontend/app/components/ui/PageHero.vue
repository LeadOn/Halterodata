<script setup lang="ts">
/**
 * Bandeau marine en haut de page, dans le prolongement de la navigation du
 * layout, fermé par la bande tricolore.
 */
</script>

<template>
  <section class="bg-stripes text-on-navy">
    <div class="page-container pt-8 pb-12 sm:pt-12 sm:pb-16">
      <slot />
    </div>
    <UiTricolorStripe />
  </section>
</template>
