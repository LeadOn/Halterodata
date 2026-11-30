# AGENTS.md — frontend

Site public de consultation des résultats de l'haltérophilie française. Il lit
l'API Halterodata (`../backend`) et n'a ni compte ni authentification. Les
règles communes au dépôt sont dans [`../AGENTS.md`](../AGENTS.md).

## Stack

- Nuxt 4 en rendu serveur (SSR), dossier `app/`, cache SWR de Nitro
- Vue Composition API, `<script setup lang="ts">` uniquement
- TypeScript strict ; `any` est une erreur ESLint
- Tailwind CSS v4, design system déclaré dans `app/assets/css/main.css`
- Polices servies par le site via `@fontsource` (Figtree, Unbounded, Barlow
  Condensed), chargées dans `nuxt.config.ts` : aucun CDN de polices tiers
- Vitest en environnement Nuxt (`@nuxt/test-utils`, happy-dom)
- Aucune librairie d'UI ni de validation : composants et parseurs sont écrits
  ici. Toute nouvelle dépendance se valide d'abord.

Langue : commentaires, interface et messages d'erreur en français ;
identifiants en anglais.

## Commandes

Depuis `frontend/`, avec la version de Node de `.nvmrc` :

```bash
npm ci          # installe et lance `nuxt prepare`
npm run dev     # http://localhost:3000
```

**Vérification**, obligatoire avant de considérer une tâche terminée. Il n'y a
pas de CI : rien d'autre ne la lancera.

```bash
npm run lint && npm run format:check && npm run typecheck && npm test && npm run build
```

`npm run lint:fix` et `npm run format` corrigent automatiquement ;
`npm run test:watch` lance Vitest en continu. Le typecheck n'est branché ni
sur `dev` ni sur `build` : seul `npm run typecheck` le joue.

**Avant un déploiement**, en plus :

```bash
npm audit --omit=dev --audit-level=high
```

Rien ne construit le `Dockerfile` (multi-étapes, `USER node`, `HEALTHCHECK`
sur `/`) automatiquement : le reconstruire et le lancer à la main quand il
change.

## Variables d'environnement

Elles sont lues au démarrage, jamais figées au build : une même image sert
tous les environnements (voir `.env.example`).

- `NUXT_PUBLIC_API_BASE_URL` : URL de l'API. Par défaut, l'API hébergée ; en
  local, `http://localhost:5184` (voir `../backend/AGENTS.md`).
- `NUXT_API_TOKEN` : jeton injecté par `lib/api/config.ts` si l'API devient
  authentifiée. Privé, jamais exposé au client.

## Pages

| Route               | Contenu                                                                                                                |
| ------------------- | ---------------------------------------------------------------------------------------------------------------------- |
| `/`                 | Barre de recherche, compétition en cours à la une, liste paginée des compétitions (~10 000)                            |
| `/athlete/[id]`     | Identité (âge, sexe, catégorie, club), saison vs records, progression par saison, réussite des essais, résultats       |
| `/competition/[id]` | Compteurs, résultats classés par catégorie et série (rang, podium), filtre par catégorie, athlète, club ou licence     |
| `/clubs`            | Clubs, paginés et cherchables                                                                                          |
| `/club/[name]`      | Athlètes du club classés par IWF sur une saison (`?saison=`), filtre par sexe et par nom, compétitions de la saison    |
| `/classements`      | Chiffres du site, classements par catégorie de poids (`?saison=` `?sexe=` `?tri=` `?categorie=`), top clubs            |
| `/recherche`        | Recherche globale (`?q=`, `?type=`, `?page=`) : athlètes (nom dans n'importe quel ordre, licence), clubs, compétitions |

Un identifiant de route qui n'est pas un entier positif donne un 404 sans
appeler l'API.

### Navigation

Trois entrées (Compétitions, Classements, Clubs) et la recherche, qui ouvre
`/recherche` comme la barre de l'accueil ; le logo mène à l'accueil. Les
athlètes se trouvent par la recherche, les classements, les clubs et les
résultats, pas par une liste. Tout nom d'athlète, de club ou
de compétition est un lien. Les filtres qui méritent d'être partagés (saison,
sexe, tri, catégorie) vivent dans l'URL ; le filtre de nom d'une page reste
local, comme le tri d'un tableau. Les sections d'une fiche athlète sont des ancres (`#records`,
`#progression`, `#reussite`, `#resultats`).

## Arborescence

```
app/
├─ app.config.ts            contenu éditorial (photos des fiches athlètes)
├─ app.vue · error.vue      racine et page d'erreur (404 / 5xx)
├─ layouts/default.vue      en-tête marine et filet tricolore, pied de page
├─ pages/                   index, athlete/[id], competition/[id], clubs,
│                           club/[name], classements, recherche
├─ components/
│  ├─ ui/                   primitives du design system, sans logique métier
│  ├─ Athlete/              List, Profile, Records, Progress, Success,
│  │                        SeasonResults
│  ├─ Club/                 AthleteTable, List
│  ├─ Competition/          Featured, Header, List, ResultsTable, Status
│  └─ Ranking/              CategoryCard, SeasonBars
├─ composables/             usePaginatedSearch, useTableSort, useUncachedOnFailure
├─ lib/
│  ├─ api/                  config.ts (client unique), athleteApi, competitionApi,
│  │                        clubApi, rankingApi
│  ├─ types/                interfaces des entrées/sorties de l'API
│  └─ utils/                parse, apiParsers, format, competition, results,
│                           athlete, athleteResults, category, season, club,
│                           ranking, chart, pagination, sort
└─ assets/css/main.css      jetons du design system, utilitaires, reset
public/                     favicons, photos des fiches athlètes, robots.txt
tests/
├─ unit/                    parseurs, utilitaires, composables
└─ components/              montage de composants
```

## Conventions de nommage

- **Composants** : fichiers en PascalCase, auto-importés avec leur dossier en
  préfixe (`ui/Badge.vue` donne `<UiBadge>`, `Competition/ResultsTable.vue`
  donne `<CompetitionResultsTable>`). Le code ne les importe jamais
  explicitement : garder cette habitude.
- **Composables** : un fichier par fonction, au nom de la fonction
  (`useCompetitionSearch.ts`).
- **Appels API** : `lib/api/<famille>Api.ts`, un fichier par famille
  d'endpoints, fonctions `get<Ressource>[By<Critère>]`.
- **Types** : `lib/types/`, un fichier par ressource en PascalCase. Une forme
  renvoyée par l'API se termine par `Dto` (`AthleteDto`, `CompetitionDto`).
- **Utilitaires** : `lib/utils/`, fichiers en camelCase regroupés par domaine
  (`competition.ts`, `pagination.ts`), importés explicitement depuis
  `~/lib/...`.
- **Tests** : `tests/unit/<sujet>.spec.ts` et
  `tests/components/<Composant>.spec.ts`.
- **Templates** : props et événements en kebab-case (`:current-page`,
  `@page-change`) ; camelCase dans `<script setup>`.

## Accès aux données

Circuit imposé, sans raccourci :

```
page ─► useCompetitionSearch (listes paginées de compétitions)
     ─► useAsyncData (tout autre chargement)
          └─► lib/api/<famille>Api.ts ─► apiRequest (lib/api/config.ts)
                                            └─► parseur de lib/utils/apiParsers.ts
                                                  └─► types de lib/types/
```

- **Réseau.** Seul `apiRequest` parle à l'API : délai de 10 s, une relance sur
  408 / 429 / 5xx. Aucun `fetch`, `$fetch` ni `useFetch` hors de `lib/api/`.
- **Validation.** Toute réponse passe par un parseur de `apiParsers.ts`, bâti
  sur les primitives de `parse.ts`. Jamais de `as` sur une donnée de l'API : un
  cast ne vérifie rien. Une réponse non conforme lève `ApiContractError`.
- **Nouvel endpoint** : un type dans `lib/types/`, un parseur dans
  `apiParsers.ts` avec son test, une fonction dans `lib/api/`. Si la route
  vient d'un changement du back, les deux côtés se mettent à jour dans le même
  changement.
- **Chargement.** `useAsyncData` (SSR, SEO), jamais `onMounted` + `ref`. Une
  liste paginée de l'API (compétitions, clubs) passe toujours par
  `usePaginatedSearch`.
- **Erreurs.** `apiRequest` convertit tout échec en `createError` portant le
  code HTTP. La page relance l'erreur de sa ressource principale au niveau du
  setup (`throw`, ce qui affiche `error.vue`) et affiche `UiErrorState` avec
  relance pour une ressource secondaire. Jamais de `console.error` comme seule
  gestion.
- **`server/`** : ne pas créer de proxy API sans demande explicite.

## Rendu et cache

- En production, les pages sont servies en SWR depuis un **cache partagé**
  entre visiteurs (`routeRules` du bloc `$production` de `nuxt.config.ts` :
  5 min pour `/`, 10 min pour un athlète, 1 h pour une compétition, 10 min
  pour les clubs et les classements).
  Ajuster ces durées plutôt que d'ajouter un cache ailleurs. Le cache est sur
  disque et non en mémoire, à cause du volume de pages crawlables.
- Rien de ce qui dépend du visiteur ou de l'heure (« il y a 2 h ») ne se rend
  côté serveur : le HTML servi a pu être généré pour un autre visiteur, il y a
  jusqu'à une heure.
- Titre et description de chaque page via `useSeoMeta`.

## Code

- `import type` pour tout import qui ne sert qu'au typage.
- `lib/types/` : des `interface` / `type`, jamais de `class`.
- Libellés, formats de date et variantes de badge : fonctions de `lib/utils/`,
  jamais de calcul dans un template. Préférer un `computed` à une expression
  longue dans le template.
- Contenu éditorial (photos des athlètes…) dans `app.config.ts`, jamais en dur
  dans un composant.
- Un composant a une racine unique (pas de commentaire à la racine du
  template).
- Préfixer par `_` une variable volontairement inutilisée.

## Design system « Tricolore »

Identité bleu-blanc-rouge, lue comme une feuille de compétition : en-tête et
bandeaux de page marine à plat, contenu sur fond clair, lignes et chiffres
alignés plutôt que cartes et tuiles. Le drapeau n'apparaît qu'une fois, en
filet de 3 px sous l'en-tête. La maquette d'origine est un canevas Claude
Design (« Identité v3 — Tricolore ») ; le code fait foi.

- **Thème** : clair et sombre selon `prefers-color-scheme`, sans bascule ni
  état client (cache SSR partagé). Les primitives `--hd-*` changent par thème,
  les composants n'utilisent que les jetons sémantiques.
- **Jetons de couleur** (`main.css`) : `canvas`, `surface`, `sunken`, `line`,
  `line-strong` ; `fg`, `fg-strong` (titres), `fg-muted` ; `primary` (aplat
  rouge des actions et du direct) et `on-primary` ; `accent` (texte rouge),
  `link` (bleu), `success`, `danger` ; `navy`, `navy-raised` et `on-navy*`
  pour les bandeaux ; `tricolor-*`, `medal-*`.
- **Polices** : `font-sans` (Figtree) pour le texte, `font-display`
  (Unbounded, `font-extrabold uppercase tracking-tight`) pour le logo et le
  `h1` de page seulement, `font-condensed` (Barlow Condensed, `tabular-nums`)
  pour les titres de section, les chiffres et les libellés de tableau.
- **Rouge** : direct (« En cours »), action principale, essai manqué, IWF.
  Une pilule choisie ou la page courante sont à l'encre (`bg-fg
text-canvas`), jamais en rouge.
- **À ne pas réintroduire** : tuiles de chiffres (une `UiFactList` à la place),
  titre en deux tons, surtitre au-dessus d'un titre, carte dans une carte,
  verre ou flou décoratif, anneau de progression, rayures de fond.
- **Utilitaire maison** : `page-container` (largeur et marges du contenu).
- **Primitives `ui/`** : `UiButton`, `UiCard`, `UiBadge`, `UiStat`,
  `UiPillGroup` (choix exclusif en pilules `aria-pressed`), `UiRankBadge`
  (rang avec médaille), `UiChartTooltip` (bulle de valeur d'un graphique),
  `UiSectionHeader` (titre de section d'un seul ton), `UiPageHero`
  (bandeau marine de page), `UiFactList` (ligne de faits d'un bandeau),
  `UiDatedList` (lignes datées groupées par mois), `UiDateTile` (jour et
  jour de la semaine d'une ligne datée), `UiTricolorStripe`, `UiLogo`,
  `UiIcon`, `UiSkeleton`, `UiSearchInput`, `UiPageSizeSelect`,
  `UiPagination`, `UiLoadingState`, `UiEmptyState`, `UiErrorState`,
  `UiSortButton` (libellé cliquable d'une colonne triable).
- **Tableaux triables** (résultats d'une compétition, athlètes d'un club,
  résultats d'un athlète) : un clic trie dans le sens naturel de la colonne,
  un deuxième l'inverse, un troisième revient à l'ordre par défaut
  (`nextSort`, `useTableSort`). Le `<th>` porte `aria-sort`, le bouton
  `UiSortButton` le libellé. Une valeur absente (« — ») reste en fin de
  liste dans les deux sens. Les colonnes d'essais ne se trient pas.
- **Formes** : pilule (`rounded-full`) pour boutons, champs, sélecteurs et
  badges ; `rounded-xl` pour les cartes et les listes. Une liste est un seul
  conteneur à lignes séparées par des filets, pas une pile de cartes. Pas
  d'ombre : la hiérarchie passe par les bordures et les fonds.
- **Mouvement** : 150 à 300 ms, couleurs et `transform` uniquement.
- **Graphiques** : SVG écrit à la main, sans librairie. La géométrie se
  calcule dans `lib/utils/chart.ts` (testée), le composant ne fait que tracer.
  Chaque graphique a un `aria-label` qui résume les valeurs ; la courbe de
  progression a aussi son tableau des valeurs. La valeur d'un point ou d'une
  barre s'affiche au survol comme au focus clavier (`UiChartTooltip`) : des
  bandes transparentes (`buildHoverBands`) couvrent toute la hauteur, focusables
  et portant chacune la valeur dans leur `aria-label`.

## Composants, style et accessibilité

- Réutiliser les primitives de `components/ui/` avant d'écrire du Tailwind.
  Une UI répétée devient un composant.
- Tailwind uniquement : pas de bloc `<style>` (ESLint bloquant), ni Sass, ni
  CSS-in-JS. Utilitaires Tailwind plutôt que `style` en ligne, sauf pour une
  valeur calculée (largeur d'une barre de pourcentage).
- Couleurs : jetons sémantiques de `main.css`, jamais de valeur hexadécimale
  dans un composant.
- Formatage et ordre des classes : Prettier, ne pas les régler à la main.
- Une donnée absente s'affiche `—` (`PLACEHOLDER` de `lib/utils/format.ts`),
  jamais `0` ni une valeur inventée. `formatKg` et `formatScore` s'en
  chargent.
- La couleur ne porte jamais seule une information : un badge a toujours son
  texte, un essai manqué est entre parenthèses et barré.
- Icône décorative en `aria-hidden="true"`, bouton sans texte avec un
  `aria-label`. La page est déclarée `lang="fr"` et `main.css` respecte
  `prefers-reduced-motion` : garder les deux.

## Tests

Vitest en environnement Nuxt (`mountSuspended` pour les composants et les
composables). Tout parseur, utilitaire ou composable ajouté ou modifié a son
test dans `tests/unit/` ; un composant avec de la logique d'affichage a le sien
dans `tests/components/`. Un test ne dépend jamais de l'API réelle : il passe
un faux `fetcher` ou des données écrites en dur.

## Pièges

Chacun est facile à réintroduire et difficile à diagnostiquer.

- **`createError` levé dans le handler de `useAsyncData` n'atteint jamais
  Nuxt.** `useAsyncData` le capture dans `error` et la réponse reste en 200.
  Lire `error.value` et le relancer au niveau du setup, comme le font les pages.
- **`useSeoMeta` vient après les refs qu'il lit.** Placé au-dessus d'un `const`
  qu'il déréférence, il tombe dans la zone morte temporelle et casse
  l'hydratation.
- **Les hooks de cycle de vie s'enregistrent avant tout `await` de premier
  niveau.** Après un `await`, il n'y a plus d'instance active et le hook est
  ignoré sans erreur.
- **La `data` de `useAsyncData` est une ref superficielle.** Muter un champ
  imbriqué ne déclenche rien : réassigner la valeur.
- **Un composant qui copie une prop dans un `ref` se fige sur la première
  valeur.** Lire les props par `computed`.
- **Les parseurs font foi, pas le Swagger.** Celui de l'API hébergée, tant
  qu'elle n'a pas été redéployée, annonce un objet sur les routes de liste
  alors qu'elles renvoient `{page, resultsPerPage, total, results}`. Le back
  du dépôt est corrigé : son contrat est figé par `ApiContractTests`.
- **L'API impose son tri** (compétitions par date décroissante) et n'en
  propose pas d'autre. Ne pas trier côté client une liste paginée par l'API :
  le tri ne porterait que sur la page courante. Le tri des tableaux n'existe
  que là où l'API renvoie toutes les lignes en une réponse.
- **Trier les résultats d'une compétition les met à plat.** Sans tri, ils
  sont groupés par catégorie et classés au total ; avec un tri, ils forment
  une seule liste triée avant la pagination, la catégorie passe sous le nom
  et le rang reste celui de la catégorie.
- **TypeScript reste en 6.x** : `vue-tsc` 3 ne sait pas lancer TypeScript 7
  (`ERR_PACKAGE_PATH_NOT_EXPORTED` sur `typescript/lib/tsc`), et le
  typecheck tombe.
- **La date .NET `0001-01-01` signifie « inconnue ».** `optionalApiDate` la
  convertit en `null` à la frontière.
- **Les dates de l'API n'ont pas de fuseau** (`2025-03-15T00:00:00`). Lues en
  heure locale par le serveur comme par le navigateur, elles donnent le même
  jour des deux côtés. Introduire un fuseau ou une conversion UTC sans fixer
  `timeZone` dans `Intl.DateTimeFormat` décalerait des jours et casserait
  l'hydratation.
- **Un essai négatif est un essai manqué** (`-120` s'affiche `(120)`) ; `0` ou
  `null` est un essai non tenté (`—`). Passer par `getAttemptDisplay` et
  `getAttemptClass`.
- **Le rouge des aplats n'est pas un rouge de texte.** `primary` (#D7263D)
  n'atteint pas 4,5:1 en texte sur les fonds clairs : du texte rouge utilise
  `accent`, et `on-navy-accent` sur les bandeaux marine.
- **Le classement est calculé côté client, sur toute la compétition.**
  `rankDetails` (`lib/utils/results.ts`) classe par total dans chaque
  catégorie avant le filtre et la pagination ; deux totaux égaux partagent le
  rang, faute de critère de départage dans l'API. Ce tri est permis ici parce
  que l'API renvoie tous les résultats d'une compétition en une réponse.
- **Noms de compétition très longs** (jusqu'à 130 caractères) : le titre de
  la page compétition reste plus petit que celui de l'accueil pour ne pas
  déborder en Unbounded capitales.
- **`lastStats` et `bestStats` d'un athlète sont toujours des objets**, dont
  tous les champs valent `null` sans résultat. Le parseur accepte aussi
  `null` : garder les deux cas.
- **Les catégories changent d'une saison à l'autre** (79 et 88 kg en
  2025–26, 75, 85 et 95 kg en 2026–27). Toujours lire la catégorie du
  résultat (`parseCategory`, `lib/utils/category.ts`), jamais une liste
  fixe. Elle porte aussi la catégorie d'âge et le sexe (« SEN M 85 », espace
  insécable avant le poids).
- **Ne pas recalculer les meilleurs mouvements à partir des essais.** En U13,
  Scoresheet additionne les essais : le meilleur arraché n'est pas le
  meilleur essai. Records et courbes lisent `bestSnatch`, `bestCj`, `total` ;
  seuls les taux de réussite lisent les essais.
- **L'âge se calcule à l'année près, avec l'année en cours** (`getAge`) :
  les résultats ne donnent que l'année de naissance. Le cache SSR étant
  court, un âge en retard d'un an ne survit pas au 1er janvier. La fiche
  athlète de Scoresheet montre la date complète : ne pas la reprendre, ce
  serait republier la date de naissance de mineurs.
- **Un club est identifié par son nom**, tel que Scoresheet l'écrit
  (« ASPTT STRASBOURG »). Il passe encodé dans l'URL du site
  (`getClubLink`) et en paramètre de requête vers l'API (`?name=`), car il
  peut contenir une barre oblique.
- **Une page rendue sans une de ses données serait mise en cache.** Une
  ressource secondaire en erreur (`UiErrorState`) laisse la page en 200 : le
  cache SWR la resservirait à tous pendant toute sa durée (vu en local quand
  le front démarre avant l'API). Chaque page appelle `useUncachedOnFailure`
  après ses chargements : la réponse part en 503, que Nitro ne garde pas.
- **Le cache de rendu n'existe qu'en production** (`$production` de
  `nuxt.config.ts`) : en `npm run dev`, chaque requête rend la page à jour.
  Après un `npm run build`, le build lit un nouveau dossier de cache
  (`halterodata-cache/<horodatage>` dans le dossier temporaire du système) :
  une page en cache d'un build précédent pointerait vers des fichiers JS
  supprimés. Les dossiers des anciens builds ne sont pas nettoyés.
- **Une classe passée à un composant s'ajoute à celles de sa racine** : `hidden`
  sur `<UiLogo>` ou `<CompetitionStatus>` perd face à leur `inline-flex`.
  Envelopper le composant pour le masquer selon la largeur.
- **Vue supprime l'espace entre deux éléments séparés par un retour à la
  ligne.** Un séparateur « · » suivi d'un composant sur la ligne suivante se
  colle à lui : mettre l'espace dans le séparateur (`·&nbsp;`).
- **En thème sombre, le marine des bandeaux est presque celui du fond.**
  `UiPageHero` garde son filet bas (`border-line`) pour que la limite se voie.

## Lacunes connues

- **Pas de CI** : lint, typecheck, tests et build ne tournent que lorsque
  quelqu'un les lance.
- **Pas de test de bout en bout** : seuls des tests unitaires et de composants
  existent.
- **Pas de suivi d'erreurs** : une erreur est affichée au visiteur, mais
  remontée nulle part.
- **`overrides` de `package.json`** : `glob` et `minimatch` y sont forcés en
  versions corrigées (alertes modérées tirées par Nuxt et `@vue/test-utils`,
  que `npm audit fix` ne savait corriger qu'en rétrogradant ces paquets). À
  retirer dès que leurs dépendances directes suivent.
- **Pas de comparaison à la moyenne de la catégorie** dans la réussite des
  essais, ni de records de France : il faudrait un agrégat national côté API
  et l'import de la page « Records de France » de Scoresheet.
- **Pas de barre d'onglets mobile** : sur mobile, l'en-tête garde le
  monogramme, Classements, Clubs et la recherche ; Compétitions n'y figure
  pas.
- **Courbes limitées aux saisons importées** : Scoresheet publie les saisons
  depuis 2019–20.
- **Pas d'optimisation d'images** : les photos des fiches athlètes sont
  servies telles quelles (300 à 450 Ko).
- **`favicon.ico` montre encore l'ancien logo** : les navigateurs récents
  prennent `favicon.svg`, l'`.ico` n'est qu'un repli à régénérer.
- `public/img/svg/` contient deux icônes héritées de GameOn (`fifagame.svg`,
  `lol.svg`) que rien n'utilise.
