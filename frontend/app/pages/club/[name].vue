<template>
  <div>
    <UiPageHero>
      <nav aria-label="Fil d'Ariane" class="text-on-navy-muted text-sm">
        <NuxtLink to="/" class="hover:text-on-navy">Accueil</NuxtLink>
        <span aria-hidden="true"> › </span>
        <NuxtLink to="/clubs" class="hover:text-on-navy">Clubs</NuxtLink>
        <span aria-hidden="true"> › </span>
        <span class="text-on-navy">{{ clubName }}</span>
      </nav>
      <h1
        class="font-display mt-5 text-3xl leading-[1.05] font-extrabold tracking-tight text-balance uppercase sm:text-5xl">
        {{ clubName }}
      </h1>
      <p v-if="club?.season" class="text-on-navy-muted mt-3">
        Saison {{ formatSeason(club.season.name) }}
      </p>
      <UiFactList :facts="facts" class="mt-8" />
    </UiPageHero>

    <div class="page-container py-12 sm:py-16">
      <UiSectionHeader
        title="Athlètes"
        description="Classés par leur meilleur IWF de la saison. Un nom ouvre la fiche de l'athlète.">
        <UiPillGroup
          v-if="seasonOptions.length > 1"
          :model-value="club?.season?.id ?? null"
          label="Saison"
          :options="seasonOptions"
          @update:model-value="selectSeason" />
      </UiSectionHeader>

      <UiCard :padded="false" class="overflow-hidden">
        <div
          class="border-line flex flex-col gap-4 border-b p-4 sm:p-5 lg:flex-row lg:items-center lg:justify-between">
          <UiPillGroup v-model="sex" label="Sexe" :options="SEX_OPTIONS" />
          <UiSearchInput
            v-model="searchTerm"
            label="Nom, catégorie, licence"
            submit-label="Filtrer"
            class="lg:w-[28rem]"
            @clear="searchTerm = ''" />
        </div>

        <UiEmptyState
          v-if="rankedAthletes.length === 0"
          title="Aucun athlète ne correspond."
          description="Changez de saison, de sexe ou de recherche." />
        <ClubAthleteTable v-else :athletes="rankedAthletes" />

        <p class="border-line text-fg-muted border-t px-5 py-4 text-sm">
          <span class="font-condensed text-fg-strong text-base font-bold">
            {{ rankedAthletes.length }}
          </span>
          athlète(s) affiché(s) sur
          <span class="font-condensed text-fg-strong text-base font-bold">
            {{ club?.athletes.length ?? 0 }}
          </span>
          · réussite : essais réussis sur essais tentés
        </p>
      </UiCard>

      <section v-if="club && club.competitions.length > 0" class="mt-14">
        <UiSectionHeader title="Compétitions de la saison" />
        <UiDatedList :items="club.competitions" :get-link="getCompetitionLink">
          <template #item="{item}">
            <span class="min-w-0 flex-1">
              <span
                class="text-fg-strong group-hover:text-link block font-semibold transition-colors duration-150">
                {{ item.name ?? PLACEHOLDER }}
              </span>
              <span class="text-fg-muted mt-0.5 block text-sm">
                {{ item.athletes }} athlète(s) du club
              </span>
            </span>
          </template>
        </UiDatedList>
      </section>
    </div>
  </div>
</template>

<script setup lang="ts">
import {getClub} from "~/lib/api/clubApi";
import {formatCategory} from "~/lib/utils/category";
import {rankClubAthletes} from "~/lib/utils/club";
import {PLACEHOLDER, formatInteger, formatScore} from "~/lib/utils/format";
import {formatSeason} from "~/lib/utils/season";

const route = useRoute();
const router = useRouter();

const clubName = computed(() => {
  const raw = Array.isArray(route.params.name)
    ? route.params.name[0]
    : route.params.name;
  return (raw ?? "").trim();
});

if (clubName.value === "") {
  throw createError({statusCode: 404, statusMessage: "Club introuvable."});
}

/** Saison demandée dans l'URL (`?saison=`), sinon la plus récente du club. */
const seasonId = computed(() => {
  const parsed = Number(route.query.saison);
  return Number.isInteger(parsed) && parsed > 0 ? parsed : undefined;
});

const {data: club, error} = await useAsyncData(
  () => `club-${clubName.value}-${seasonId.value ?? "latest"}`,
  () => getClub(clubName.value, seasonId.value),
  {watch: [clubName, seasonId]},
);

if (error.value) {
  throw error.value;
}

const seasonOptions = computed(() =>
  (club.value?.seasons ?? [])
    .slice(0, 4)
    .map((season) => ({label: formatSeason(season.name), value: season.id})),
);

function selectSeason(id: number | null): void {
  void router.replace({query: id ? {saison: id} : {}});
}

const SEX_OPTIONS = [
  {label: "Tous", value: null},
  {label: "Femmes", value: "F"},
  {label: "Hommes", value: "M"},
];
const sex = ref<string | null>(null);
/** Filtre local et réactif : il s'applique à la frappe, sans validation. */
const searchTerm = ref("");

const rankedAthletes = computed(() => {
  const search = searchTerm.value.trim().toLowerCase();
  const athletes = (club.value?.athletes ?? []).filter((entry) => {
    if (sex.value !== null && entry.sex !== sex.value) return false;
    if (!search) return true;
    return [
      entry.athlete.fullName ?? "",
      String(entry.athlete.licenceId),
      entry.category ? formatCategory(entry.category) : "",
    ].some((value) => value.toLowerCase().includes(search));
  });
  return rankClubAthletes(athletes);
});

const facts = computed(() => {
  const athletes = club.value?.athletes ?? [];
  const women = athletes.filter((entry) => entry.sex === "F").length;
  const men = athletes.filter((entry) => entry.sex === "M").length;
  const bestIwf = Math.max(0, ...athletes.map((entry) => entry.bestIwf ?? 0));
  return [
    {label: "Athlètes classés", value: formatInteger(athletes.length)},
    {label: "Femmes / hommes", value: `${women} / ${men}`},
    {
      label: "Compétitions disputées",
      value: formatInteger(club.value?.competitions.length ?? 0),
    },
    {label: "Meilleur IWF du club", value: formatScore(bestIwf)},
  ];
});

function getCompetitionLink(competition: {id: number}): string {
  return `/competition/${competition.id}`;
}

useSeoMeta({
  title: () => clubName.value,
  description: () =>
    `${clubName.value} : ses athlètes classés par points IWF, leurs records et ses compétitions.`,
  ogTitle: () => `${clubName.value} — Halterodata`,
});
</script>
