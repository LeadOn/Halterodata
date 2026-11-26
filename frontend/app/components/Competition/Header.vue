<script setup lang="ts">
import type {CompetitionDetailedDto} from "~/lib/types/Competition";
import {
  formatLongDate,
  getGenderLabel,
  getStatusLabel,
  getTypeLabel,
  isInProgress,
} from "~/lib/utils/competition";
import {PLACEHOLDER, formatInteger} from "~/lib/utils/format";
import {countResults} from "~/lib/utils/results";

/** En-tête de la page compétition, dans le bandeau marine. */
const props = defineProps<{competition?: CompetitionDetailedDto | null}>();

const state = computed(() => props.competition?.state ?? -1);

const meta = computed(() =>
  [props.competition?.league, formatLongDate(props.competition?.date ?? null)]
    .filter(Boolean)
    .join(" · "),
);

const counters = computed(() => {
  const counts = countResults(props.competition?.details ?? []);
  return [
    {label: "participants", value: counts.participants},
    {label: "catégories", value: counts.groups},
    {label: "clubs", value: counts.clubs},
  ].map((counter) => ({...counter, value: formatInteger(counter.value)}));
});

const tags = computed(() => [
  getGenderLabel(props.competition?.gender ?? -1),
  getTypeLabel(props.competition?.type ?? false),
]);
</script>

<template>
  <div>
    <nav aria-label="Fil d'Ariane" class="text-on-navy-muted text-sm">
      <ol class="flex flex-wrap items-center gap-1.5">
        <li><NuxtLink to="/" class="hover:text-on-navy">Accueil</NuxtLink></li>
        <li aria-hidden="true">›</li>
        <li>
          <NuxtLink to="/#competitions" class="hover:text-on-navy">
            Compétitions
          </NuxtLink>
        </li>
      </ol>
    </nav>

    <p
      class="font-condensed text-on-navy-accent mt-6 text-[0.9375rem] font-semibold tracking-wide uppercase">
      {{ meta || PLACEHOLDER }}
    </p>
    <h1
      class="font-display mt-2 max-w-5xl text-2xl leading-[1.1] font-extrabold tracking-tight text-balance uppercase sm:text-4xl">
      {{ competition?.name || "Compétition" }}
    </h1>

    <div class="mt-5 flex flex-wrap items-center gap-2">
      <span
        v-for="tag in tags"
        :key="tag"
        class="bg-on-navy/12 rounded-full px-3.5 py-1.5 text-sm font-semibold">
        {{ tag }}
      </span>
      <span
        :class="[
          'inline-flex items-center gap-1.5 rounded-full px-3.5 py-1.5 text-sm font-semibold',
          isInProgress(state) ? 'bg-tricolor-red' : 'border-on-navy/30 border',
        ]">
        <span
          v-if="isInProgress(state)"
          class="bg-on-navy size-1.5 animate-pulse rounded-full"
          aria-hidden="true" />
        {{ getStatusLabel(state) }}
      </span>
    </div>

    <dl class="mt-8 grid max-w-3xl grid-cols-3 gap-3">
      <div
        v-for="counter in counters"
        :key="counter.label"
        class="border-on-navy/10 bg-navy-raised/60 flex flex-col-reverse rounded-2xl border px-4 py-4 sm:px-5">
        <dt class="text-on-navy-muted mt-1 text-sm">{{ counter.label }}</dt>
        <dd class="font-condensed text-4xl leading-none font-bold tabular-nums">
          {{ counter.value }}
        </dd>
      </div>
    </dl>
  </div>
</template>
