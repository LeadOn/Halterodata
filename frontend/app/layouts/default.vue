<script setup lang="ts">
const route = useRoute();

const isHome = computed(() => route.path === "/");

const NAV_LINK_CLASS =
  "border-b-2 py-2 text-sm font-semibold transition-colors duration-150 sm:text-[0.9375rem]";
</script>

<template>
  <div class="bg-canvas flex min-h-dvh flex-col">
    <a
      href="#contenu"
      class="bg-primary text-on-primary sr-only z-50 rounded-full px-4 py-2 text-sm font-semibold focus:not-sr-only focus:fixed focus:top-3 focus:left-3">
      Aller au contenu
    </a>

    <div class="bg-stripes px-3 pt-3 sm:px-6 sm:pt-5">
      <header
        class="border-on-navy/15 bg-navy-raised/70 text-on-navy mx-auto flex h-16 max-w-[73rem] items-center justify-between gap-4 rounded-full border pr-2 pl-4 backdrop-blur sm:h-[4.25rem] sm:pr-3 sm:pl-5">
        <NuxtLink to="/" class="rounded-full" aria-label="Halterodata, accueil">
          <UiLogo />
        </NuxtLink>

        <nav
          aria-label="Navigation principale"
          class="flex items-center gap-4 sm:gap-7">
          <NuxtLink
            to="/"
            :aria-current="isHome ? 'page' : undefined"
            :class="[
              NAV_LINK_CLASS,
              isHome
                ? 'border-on-navy-accent'
                : 'text-on-navy-muted hover:text-on-navy border-transparent',
            ]">
            Accueil
          </NuxtLink>
          <NuxtLink
            to="/#competitions"
            :class="[
              NAV_LINK_CLASS,
              'text-on-navy-muted hover:text-on-navy hidden border-transparent sm:block',
            ]">
            Compétitions
          </NuxtLink>
          <NuxtLink
            to="/#recherche"
            class="bg-primary text-on-primary hover:bg-primary/90 flex h-11 items-center gap-3 rounded-full px-2 text-sm font-semibold transition-colors duration-150 sm:pl-5">
            <span class="sr-only sm:not-sr-only">Rechercher</span>
            <span
              class="bg-on-navy text-primary flex size-7 items-center justify-center rounded-full">
              <UiIcon name="search" />
            </span>
          </NuxtLink>
        </nav>
      </header>
    </div>

    <main id="contenu" tabindex="-1" class="flex-1 focus:outline-none">
      <NuxtPage />
    </main>

    <footer class="bg-stripes text-on-navy-muted">
      <UiTricolorStripe />
      <div
        class="page-container flex flex-col gap-4 py-10 text-sm sm:flex-row sm:items-center sm:justify-between">
        <UiLogo size="sm" />
        <p>
          Données issues de Scoresheet, plateforme de la Fédération Française
          d'Haltérophilie.
        </p>
      </div>
    </footer>
  </div>
</template>
