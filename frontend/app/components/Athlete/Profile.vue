<script setup lang="ts">
import type {AthleteDto} from "~/lib/types/AthleteDto";
import {getAthleteStats} from "~/lib/utils/athlete";
import {PLACEHOLDER} from "~/lib/utils/format";

/** En-tête de la fiche athlète : identité dans le bandeau marine. */
const props = defineProps<{athlete: AthleteDto}>();

const appConfig = useAppConfig();

const photo = computed(
  () =>
    appConfig.pinnedAthletes.find((pinned) => pinned.id === props.athlete.id)
      ?.photo ?? null,
);

const stats = computed(() => getAthleteStats(props.athlete));
const name = computed(() => props.athlete.fullName ?? PLACEHOLDER);

const meta = computed(() =>
  [stats.value.last.category, stats.value.last.serie]
    .filter(Boolean)
    .join(" · "),
);
</script>

<template>
  <div class="flex flex-col gap-6 sm:flex-row sm:items-center sm:gap-10">
    <img
      v-if="photo"
      :src="photo"
      :alt="`Photo de ${name}`"
      width="176"
      height="176"
      class="bg-navy-raised size-36 shrink-0 rounded-3xl object-cover object-[center_25%] sm:size-44" />
    <div class="min-w-0">
      <p
        v-if="meta"
        class="font-condensed text-on-navy-accent text-[0.9375rem] font-semibold tracking-wide uppercase">
        {{ meta }}
      </p>
      <h1
        class="font-display mt-2 text-3xl leading-[1.05] font-extrabold tracking-tight text-balance uppercase sm:text-5xl">
        {{ name }}
      </h1>
      <ul
        class="text-on-navy-muted mt-4 flex flex-wrap items-center gap-x-5 gap-y-1">
        <li v-if="athlete.currentClub" class="flex items-center gap-1.5">
          <UiIcon name="users" />
          {{ athlete.currentClub }}
        </li>
        <li class="flex items-center gap-1.5">
          <UiIcon name="flag" />
          {{ athlete.countryCode || PLACEHOLDER }}
        </li>
        <li
          v-if="athlete.licenceId"
          class="font-condensed text-base font-medium tabular-nums">
          Licence {{ athlete.licenceId }}
        </li>
      </ul>
    </div>
  </div>
</template>
