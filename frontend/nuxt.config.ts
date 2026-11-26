import {tmpdir} from "node:os";
import {join} from "node:path";

import tailwindcss from "@tailwindcss/vite";

// https://nuxt.com/docs/api/configuration/nuxt-config
/** Horodatage du build, figé dans le serveur généré : sépare les caches. */
const BUILD_ID = String(Date.now());

export default defineNuxtConfig({
  app: {
    head: {
      // Site francophone : sans cet attribut, les lecteurs d'écran lisent le
      // contenu avec une prononciation anglaise.
      htmlAttrs: {lang: "fr"},
      titleTemplate: "%s | Halterodata",
      title: "Statistiques d'haltérophilie française",
      meta: [
        {
          name: "description",
          content:
            "Résultats des compétitions et performances des athlètes de la Fédération Française d'haltérophilie.",
        },
        // Couleur du bandeau marine du haut, identique dans les deux thèmes.
        {name: "theme-color", content: "#0b1b33"},
        {property: "og:site_name", content: "Halterodata"},
        {property: "og:type", content: "website"},
      ],
      link: [
        {rel: "icon", type: "image/svg+xml", href: "/favicon.svg"},
        {rel: "icon", type: "image/x-icon", href: "/favicon.ico", sizes: "any"},
      ],
    },
  },
  compatibilityDate: "2025-07-15",
  devtools: {enabled: true},
  css: [
    // Polices de l'identité, servies par le site (pas de CDN tiers). Les
    // `unicode-range` ne font télécharger que les sous-ensembles utilisés.
    "@fontsource-variable/figtree/wght.css",
    "@fontsource-variable/unbounded/wght.css",
    "@fontsource/barlow-condensed/500.css",
    "@fontsource/barlow-condensed/600.css",
    "@fontsource/barlow-condensed/700.css",
    "~/assets/css/main.css",
  ],
  modules: ["@nuxt/eslint"],
  eslint: {
    config: {
      stylistic: false,
    },
  },
  typescript: {
    strict: true,
    // Le typecheck n'est pas branché sur le dev/build (trop lent au quotidien) :
    // il est joué explicitement via `npm run typecheck`.
    typeCheck: false,
  },
  // Cache de rendu en production seulement : en développement, chaque requête
  // rend la page à jour (code modifié, API redémarrée).
  $production: {
    // Les résultats d'une compétition terminée ne changent plus : les rendre à
    // chaque requête est du gaspillage. `swr` sert la version en cache et
    // revalide en arrière-plan.
    routeRules: {
      "/": {swr: 300},
      "/athlete/**": {swr: 600},
      "/competition/**": {swr: 3600},
      "/club/**": {swr: 600},
      "/clubs": {swr: 600},
      "/classements": {swr: 600},
    },
    nitro: {
      // Cache sur disque plutôt qu'en mémoire : le site expose 10 148 pages
      // compétition et autorise le crawl (public/robots.txt), ce qui ferait
      // croître sans borne un cache mémoire. Driver intégré à unstorage.
      // Un dossier par build : une page rendue par un build précédent
      // pointerait vers des fichiers JS qui n'existent plus.
      storage: {
        cache: {
          driver: "fs",
          base: join(tmpdir(), "halterodata-cache", BUILD_ID),
        },
      },
    },
  },

  vite: {
    plugins: [tailwindcss()],
  },
  runtimeConfig: {
    // Point d'injection du token si l'API devient authentifiée.
    // Surchargeable par NUXT_API_TOKEN, jamais exposé au client.
    apiToken: "",
    public: {
      apiBaseUrl: "https://halterodata-api.valentinvirot.fr",
    },
  },
});
