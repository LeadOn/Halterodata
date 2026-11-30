<script setup lang="ts" generic="T extends {id: number; date: string | null}">
import {groupByMonth} from "~/lib/utils/competition";

/**
 * Liste de lignes datées, groupées par mois dans l'ordre reçu : colonne de
 * date, puis le contenu de la ligne (emplacement `item`). Chaque ligne est un
 * lien entier.
 */
const props = defineProps<{
  items: T[];
  getLink: (item: T) => string;
}>();

defineSlots<{item(props: {item: T}): unknown}>();

const months = computed(() => groupByMonth(props.items));
</script>

<template>
  <div class="flex flex-col gap-8">
    <section v-for="month in months" :key="month.key">
      <h3
        class="font-condensed text-fg-muted mb-2 text-base font-semibold tracking-wide uppercase">
        {{ month.label }}
      </h3>
      <ul
        class="border-line bg-surface divide-line divide-y overflow-hidden rounded-xl border">
        <li v-for="item in month.items" :key="item.id">
          <NuxtLink
            :to="getLink(item)"
            class="group hover:bg-sunken flex items-center gap-4 px-3 py-3.5 transition-colors duration-150 sm:gap-5 sm:px-5">
            <UiDateTile :date="item.date" />
            <slot name="item" :item="item" />
          </NuxtLink>
        </li>
      </ul>
    </section>
  </div>
</template>
