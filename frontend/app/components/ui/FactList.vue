<script setup lang="ts">
import type {RouteLocationRaw} from "vue-router";

/**
 * Ligne de faits d'un bandeau marine (« 15 participants · 14 catégories »).
 * Remplace les tuiles : chaque fait est un libellé et sa valeur, côte à côte
 * sous un filet, avec une précision ou un lien facultatifs.
 */
defineProps<{
  facts: {
    label: string;
    value: string;
    detail?: string;
    to?: RouteLocationRaw;
  }[];
}>();
</script>

<template>
  <dl
    class="border-on-navy/15 flex flex-wrap gap-x-10 gap-y-5 border-t pt-5 sm:gap-x-12">
    <div v-for="fact in facts" :key="fact.label" class="min-w-0">
      <dt class="text-on-navy-muted text-sm">{{ fact.label }}</dt>
      <dd
        class="font-condensed mt-1 text-[2rem] leading-none font-bold tabular-nums">
        <NuxtLink
          v-if="fact.to"
          :to="fact.to"
          class="decoration-on-navy-accent hover:text-on-navy-muted underline decoration-2 underline-offset-[6px] transition-colors duration-150">
          {{ fact.value }}
        </NuxtLink>
        <template v-else>{{ fact.value }}</template>
      </dd>
      <dd v-if="fact.detail" class="text-on-navy-muted mt-1.5 text-sm">
        {{ fact.detail }}
      </dd>
    </div>
  </dl>
</template>
