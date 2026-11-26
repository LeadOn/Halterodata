<script setup lang="ts">
import type {AthleteDto} from "~/lib/types/AthleteDto";
import {getAthleteStats, splitFullName} from "~/lib/utils/athlete";
import {
  formatAgeGroup,
  formatSex,
  formatWeightClass,
  getAge,
  parseCategory,
} from "~/lib/utils/category";
import {getClubLink} from "~/lib/utils/club";
import {PLACEHOLDER, formatKg} from "~/lib/utils/format";

/**
 * En-tête de la fiche athlète : photo (si `app.config.ts` en a une), nom,
 * puis âge, sexe, catégorie et club.
 */
const props = defineProps<{athlete: AthleteDto}>();

const appConfig = useAppConfig();

const photo = computed(
  () =>
    appConfig.athletePhotos.find(
      ({licenceId}) => licenceId === props.athlete.licenceId,
    )?.photo ?? null,
);

const name = computed(() =>
  splitFullName(props.athlete.fullName ?? PLACEHOLDER),
);
const displayName = computed(() => props.athlete.fullName ?? PLACEHOLDER);

// Âge à l'année près, d'après l'année en cours. Le cache SSR ne dure que
// quelques minutes : un âge en retard d'un an ne survit pas au 1er janvier.
const age = computed(() =>
  getAge(props.athlete.birthYear, new Date().getFullYear()),
);

const last = computed(() => getAthleteStats(props.athlete).last);
const category = computed(() => parseCategory(last.value.category));

const facts = computed(() => [
  {
    label: "Âge",
    value: age.value === null ? PLACEHOLDER : `${age.value} ans`,
    detail: props.athlete.birthYear
      ? `Naissance : ${props.athlete.birthYear}`
      : "Année inconnue",
  },
  {
    label: "Sexe",
    value: formatSex(props.athlete.sex),
    detail: "D'après ses catégories",
  },
  {
    label: "Catégorie",
    value: category.value
      ? formatWeightClass(category.value.weight)
      : PLACEHOLDER,
    detail: [
      category.value ? formatAgeGroup(category.value.ageGroup) : null,
      last.value.bodyWeight ? `pesée ${formatKg(last.value.bodyWeight)}` : null,
    ]
      .filter(Boolean)
      .join(" · "),
  },
]);
</script>

<template>
  <div class="flex flex-col gap-6 sm:flex-row sm:items-end sm:gap-10">
    <img
      v-if="photo"
      :src="photo"
      :alt="`Photo de ${displayName}`"
      width="224"
      height="272"
      class="bg-navy-raised h-56 w-44 shrink-0 rounded-3xl object-cover object-[center_25%] sm:h-68 sm:w-56" />
    <div class="min-w-0 flex-1">
      <h1
        class="font-display text-3xl leading-[1.05] font-extrabold tracking-tight text-balance uppercase sm:text-5xl">
        {{ name.firstName }}
        <span class="text-on-navy-accent">{{ name.lastName }}</span>
      </h1>
      <dl class="mt-6 grid grid-cols-2 gap-3 lg:grid-cols-5">
        <div
          v-for="fact in facts"
          :key="fact.label"
          class="bg-navy-raised/60 border-on-navy/10 rounded-2xl border px-4 py-3">
          <dt
            class="font-condensed text-on-navy-muted text-xs font-semibold tracking-wide uppercase">
            {{ fact.label }}
          </dt>
          <dd
            class="font-condensed mt-1 text-[1.75rem] leading-none font-bold tabular-nums">
            {{ fact.value }}
          </dd>
          <dd v-if="fact.detail" class="text-on-navy-muted mt-1.5 text-xs">
            {{ fact.detail }}
          </dd>
        </div>
        <NuxtLink
          v-if="athlete.currentClub"
          :to="getClubLink(athlete.currentClub)"
          class="bg-surface text-fg hover:bg-sunken col-span-2 flex items-center justify-between gap-3 rounded-2xl px-4 py-3 transition-colors duration-150">
          <span class="min-w-0">
            <span
              class="font-condensed text-fg-muted block text-xs font-semibold tracking-wide uppercase">
              Club
            </span>
            <span class="mt-1 block truncate text-lg font-bold">
              {{ athlete.currentClub }}
            </span>
            <span class="text-fg-muted mt-0.5 block text-xs tabular-nums">
              Licence {{ athlete.licenceId }}
            </span>
          </span>
          <span
            class="bg-primary text-on-primary flex size-10 shrink-0 items-center justify-center rounded-full">
            <UiIcon name="arrow-up-right" />
          </span>
        </NuxtLink>
      </dl>
    </div>
  </div>
</template>
