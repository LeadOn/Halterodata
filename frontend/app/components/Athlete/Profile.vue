<script setup lang="ts">
import type {AthleteDto} from "~/lib/types/AthleteDto";
import {getAthleteStats} from "~/lib/utils/athlete";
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

const displayName = computed(() => props.athlete.fullName ?? PLACEHOLDER);

// Âge à l'année près, d'après l'année en cours. Le cache SSR ne dure que
// quelques minutes : un âge en retard d'un an ne survit pas au 1er janvier.
const age = computed(() =>
  getAge(props.athlete.birthYear, new Date().getFullYear()),
);

const last = computed(() => getAthleteStats(props.athlete).last);
const category = computed(() => parseCategory(last.value.category));

const facts = computed(() => [
  ...identity.value,
  ...(props.athlete.currentClub
    ? [
        {
          label: "Club",
          value: props.athlete.currentClub,
          detail: `Licence ${props.athlete.licenceId}`,
          to: getClubLink(props.athlete.currentClub),
        },
      ]
    : []),
]);

const identity = computed(() => [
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
      class="bg-navy-raised h-56 w-44 shrink-0 rounded-xl object-cover object-[center_25%] sm:h-68 sm:w-56" />
    <div class="min-w-0 flex-1">
      <h1
        class="font-display text-3xl leading-[1.05] font-extrabold tracking-tight text-balance uppercase sm:text-5xl">
        {{ displayName }}
      </h1>
      <UiFactList :facts="facts" class="mt-7" />
    </div>
  </div>
</template>
