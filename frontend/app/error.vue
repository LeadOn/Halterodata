<script setup lang="ts">
import type {NuxtError} from "#app";

const props = defineProps<{error: NuxtError}>();

const isNotFound = computed(() => props.error.statusCode === 404);

const title = computed(() =>
  isNotFound.value ? "Page introuvable" : "Une erreur est survenue",
);

const message = computed(() =>
  isNotFound.value
    ? "La page ou la ressource demandée n'existe pas, ou n'est plus disponible."
    : "Les données n'ont pas pu être chargées. L'API est peut-être momentanément indisponible.",
);

function goHome(): void {
  clearError({redirect: "/"});
}
</script>

<template>
  <div class="bg-stripes text-on-navy flex min-h-dvh flex-col">
    <div class="page-container pt-6">
      <UiLogo />
    </div>
    <main class="flex flex-1 items-center justify-center px-4 py-16">
      <div class="w-full max-w-lg text-center">
        <p
          class="font-display text-on-navy-accent text-7xl font-extrabold tabular-nums sm:text-8xl">
          {{ error.statusCode }}
        </p>
        <h1
          class="font-display mt-4 text-2xl font-extrabold tracking-tight uppercase">
          {{ title }}
        </h1>
        <p class="text-on-navy-muted mt-3 leading-relaxed">{{ message }}</p>
        <UiButton class="mt-8" @click="goHome()">
          <UiIcon name="arrow-left" />
          Retour à l'accueil
        </UiButton>
      </div>
    </main>
    <UiTricolorStripe />
  </div>
</template>
