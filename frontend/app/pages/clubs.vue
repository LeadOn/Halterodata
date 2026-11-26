<template>
  <div>
    <UiPageHero>
      <nav aria-label="Fil d'Ariane" class="text-on-navy-muted text-sm">
        <NuxtLink to="/" class="hover:text-on-navy">Accueil</NuxtLink>
        <span aria-hidden="true"> › </span>
        <span class="text-on-navy">Clubs</span>
      </nav>
      <h1
        class="font-display mt-5 text-3xl leading-[1.05] font-extrabold tracking-tight uppercase sm:text-5xl">
        Les <span class="text-on-navy-accent">clubs</span>
      </h1>
      <p class="text-on-navy-muted mt-4 max-w-xl">
        Tous les clubs présents dans les résultats de Scoresheet. Chaque club
        classe ses athlètes par points IWF.
      </p>
      <UiSearchInput
        v-model="searchTerm"
        label="Rechercher un club"
        class="mt-8 max-w-2xl"
        @submit="search()"
        @clear="clearSearch()" />
    </UiPageHero>

    <div class="page-container py-14 sm:py-20">
      <UiErrorState
        v-if="error"
        message="Impossible de charger les clubs."
        @retry="refresh()" />
      <UiLoadingState v-else-if="loading && clubs.length === 0" />
      <UiEmptyState
        v-else-if="clubs.length === 0"
        title="Aucun club ne correspond."
        description="Vérifiez l'orthographe : Scoresheet écrit les clubs en capitales." />
      <template v-else>
        <ClubList :clubs="clubs" />
        <UiPagination
          class="mt-6"
          :current-page="currentPage"
          :page-size="pageSize"
          :total-items="totalItems"
          :total-pages="totalPages"
          item-label="clubs"
          @page-change="changePage" />
      </template>
    </div>
  </div>
</template>

<script setup lang="ts">
import {getClubs} from "~/lib/api/clubApi";

const {
  items: clubs,
  totalItems,
  totalPages,
  currentPage,
  pageSize,
  searchTerm,
  loading,
  error,
  search,
  clearSearch,
  changePage,
  refresh,
} = await usePaginatedSearch({key: "clubs", fetcher: getClubs, pageSize: 40});

useUncachedOnFailure(() => Boolean(error.value));

useSeoMeta({
  title: "Clubs",
  description:
    "Les clubs d'haltérophilie français présents dans les résultats de Scoresheet, et leurs athlètes classés par points IWF.",
});
</script>
