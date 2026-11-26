<script setup lang="ts">
import type {AthleteDto} from "~/lib/types/AthleteDto";
import {PLACEHOLDER, formatScore} from "~/lib/utils/format";
import {getAthleteStats} from "~/lib/utils/athlete";

/** Carte photo d'un athlète épinglé, vers sa fiche. */
const props = defineProps<{athlete: AthleteDto}>();

const appConfig = useAppConfig();

/** Photo d'illustration, définie dans `app.config.ts` (jamais en dur ici). */
const photo = computed(
  () =>
    appConfig.pinnedAthletes.find((pinned) => pinned.id === props.athlete.id)
      ?.photo ?? null,
);

const stats = computed(() => getAthleteStats(props.athlete));
const name = computed(() => props.athlete.fullName ?? PLACEHOLDER);

const meta = computed(() =>
  [props.athlete.currentClub, stats.value.last.category]
    .filter(Boolean)
    .join(" · "),
);

const lifts = computed(() => [
  {label: "Arraché", value: formatScore(stats.value.best.snatch)},
  {label: "Ép.-jeté", value: formatScore(stats.value.best.cj)},
]);
const total = computed(() => formatScore(stats.value.best.total));
</script>

<template>
  <NuxtLink
    :to="`/athlete/${athlete.id}`"
    class="group bg-navy text-on-navy relative flex h-96 overflow-hidden rounded-3xl">
    <img
      v-if="photo"
      :src="photo"
      :alt="`Photo de ${name}`"
      width="600"
      height="384"
      loading="lazy"
      class="absolute inset-0 size-full object-cover object-[center_25%] transition-transform duration-300 group-hover:scale-[1.03]" />
    <div
      class="bg-navy/90 relative mt-auto w-full rounded-2xl p-5 sm:m-4 sm:mt-auto">
      <p
        v-if="meta"
        class="font-condensed text-on-navy-muted text-sm font-semibold tracking-wide uppercase">
        {{ meta }}
      </p>
      <h3
        class="font-display mt-1 text-xl leading-tight font-extrabold tracking-tight uppercase sm:text-2xl">
        {{ name }}
      </h3>
      <div class="mt-4 flex items-end gap-5">
        <div v-for="lift in lifts" :key="lift.label">
          <p
            class="font-condensed text-on-navy-muted text-xs font-semibold tracking-wide uppercase">
            {{ lift.label }}
          </p>
          <p
            class="font-condensed text-3xl leading-none font-bold tabular-nums">
            {{ lift.value }}
          </p>
        </div>
        <div class="bg-tricolor-red rounded-xl px-3 py-1.5">
          <p
            class="font-condensed text-xs font-semibold tracking-wide uppercase">
            Total
          </p>
          <p
            class="font-condensed text-3xl leading-none font-bold tabular-nums">
            {{ total }}
          </p>
        </div>
        <span
          class="bg-on-navy text-navy ml-auto flex size-10 shrink-0 items-center justify-center rounded-full"
          aria-hidden="true">
          <UiIcon name="arrow-up-right" />
        </span>
      </div>
      <p class="text-on-navy-muted mt-3 text-xs">Records personnels, en kg</p>
    </div>
  </NuxtLink>
</template>
