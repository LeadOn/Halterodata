<script setup lang="ts">
const route = useRoute();

/**
 * Entrées de la navigation. Pas de lien « Accueil » : le logo y mène. Les
 * athlètes se trouvent par la recherche, les classements, les clubs et les
 * résultats.
 */
const NAV_LINKS = [
  {to: "/#competitions", label: "Compétitions", match: "/competition"},
  {to: "/classements", label: "Classements", match: "/classements"},
  {to: "/clubs", label: "Clubs", match: "/club"},
] as const;

function isCurrent(match: string): boolean {
  return route.path.startsWith(match);
}

const NAV_LINK_CLASS =
  "flex h-full items-center border-b-2 pt-0.5 text-sm font-semibold transition-colors duration-150 sm:text-[0.9375rem]";
</script>

<template>
  <div class="bg-canvas flex min-h-dvh flex-col">
    <a
      href="#contenu"
      class="bg-primary text-on-primary sr-only z-50 rounded-full px-4 py-2 text-sm font-semibold focus:not-sr-only focus:fixed focus:top-3 focus:left-3">
      Aller au contenu
    </a>

    <header class="bg-navy text-on-navy">
      <div class="page-container flex h-16 items-center justify-between gap-4">
        <NuxtLink to="/" class="rounded-md" aria-label="Halterodata, accueil">
          <!-- Monogramme seul sur mobile : le logotype ne laisse pas la place
               aux entrées de navigation. -->
          <span class="flex sm:hidden"><UiLogo variant="mark" /></span>
          <span class="hidden sm:flex"><UiLogo /></span>
        </NuxtLink>

        <nav
          aria-label="Navigation principale"
          class="flex h-full items-center gap-4 sm:gap-7">
          <NuxtLink
            v-for="link in NAV_LINKS"
            :key="link.to"
            :to="link.to"
            :aria-current="isCurrent(link.match) ? 'page' : undefined"
            :class="[
              NAV_LINK_CLASS,
              isCurrent(link.match)
                ? 'border-on-navy-accent'
                : 'text-on-navy-muted hover:text-on-navy border-transparent',
              link.label === 'Compétitions' ? 'hidden sm:flex' : undefined,
            ]">
            {{ link.label }}
          </NuxtLink>
          <NuxtLink
            to="/recherche"
            :aria-current="isCurrent('/recherche') ? 'page' : undefined"
            class="border-on-navy/20 bg-navy-raised text-on-navy-muted hover:border-on-navy/40 hover:text-on-navy flex h-10 items-center gap-2.5 rounded-full border px-3 text-sm font-medium transition-colors duration-150 sm:w-56 sm:px-4">
            <UiIcon name="search" />
            <span class="sr-only sm:not-sr-only">Rechercher</span>
          </NuxtLink>
        </nav>
      </div>
      <UiTricolorStripe />
    </header>

    <main id="contenu" tabindex="-1" class="flex-1 focus:outline-none">
      <NuxtPage />
    </main>

    <footer class="bg-navy text-on-navy-muted">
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
