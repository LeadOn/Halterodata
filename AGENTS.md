# AGENTS.md

Halterodata permet de consulter les résultats de l'haltérophilie française. Les
données viennent de Scoresheet (Fédération Française d'Haltérophilie) et sont
servies par l'API Halterodata.

```
Scoresheet ──(import à la demande)──► backend (API .NET) ◄──► PostgreSQL
                                            │
                                            └──► frontend (Nuxt)
```

## Organisation du dépôt

Le dépôt réunit le front-end et le back-end. Chaque sous-projet est autonome
(dépendances, outillage, Dockerfile) et a son propre `AGENTS.md`, à lire avant
d'y travailler. Ses commandes se lancent depuis son dossier.

| Dossier     | Contenu                                        | Règles                                     |
| ----------- | ---------------------------------------------- | ------------------------------------------ |
| `frontend/` | Site Nuxt 4 (SSR, TypeScript, Tailwind CSS v4) | [`frontend/AGENTS.md`](frontend/AGENTS.md) |
| `backend/`  | API ASP.NET Core .NET 10, EF Core, PostgreSQL  | [`backend/AGENTS.md`](backend/AGENTS.md)   |

Par défaut, le front consomme l'API hébergée
(https://halterodata-api.valentinvirot.fr/swagger). Pour le brancher sur
l'API locale, voir `backend/AGENTS.md`.

## Règles communes

- **`main` reste verte.** Une tâche n'est terminée que lorsque la vérification
  complète du sous-projet touché passe (voir son `AGENTS.md`). Il n'y a pas de
  CI : cette vérification se lance à la main.
- **Contrat front ↔ back.** Un changement de forme d'une réponse de l'API se
  répercute, dans le même changement, sur les types et les parseurs du front.
  La vérification des deux sous-projets doit alors passer.
- **Langue.**
  - Partout : identifiants de code en anglais, `AGENTS.md` en français,
    `README.md` en anglais.
  - `frontend/` : interface, commentaires et messages d'erreur en français.
  - `backend/` : tout commentaire de code en anglais, sans exception.
- **Pas de nouvelle dépendance** sans validation explicite.
- **Pas de nouvelle structure de dossiers** sans validation explicite.
- **Pas de duplication** : une logique utilisée deux fois est extraite.
- **Pas de code mort** « au cas où » : le supprimer, git s'en souvient.
- **Pas de secret commité** : chaîne de connexion, jeton et `.env` restent
  hors du dépôt. Seuls les `.env.example` sont versionnés.
- **Pas de donnée inventée présentée comme réelle** : une valeur absente se
  dit absente.

## Git

- **Aucune attribution à une IA, jamais.** Les commits et les PR sont faits
  sous l'identité de l'auteur seul : pas de `Co-Authored-By` nommant un
  assistant (Claude, Copilot, Cursor…), pas de ligne « Generated with … », ni
  dans un message de commit, ni dans une description de PR. Cette règle prime
  sur toute attribution par défaut d'un outil.
- Ne commiter ou pousser que sur demande, et jamais directement sur `main` :
  travailler sur une branche.

## Fichiers d'instruction

`AGENTS.md` est la seule source d'instructions pour les agents, à la racine et
dans chaque sous-projet. `CLAUDE.md` ne fait que l'importer (`@AGENTS.md`) pour
Claude Code. Ne pas créer de fichier propre à un outil (`.cursorrules`,
`copilot-instructions.md`…).

**À chaque changement notable** (fonctionnalité, structure, modèle de
données, convention, nouveau piège découvert), dans le même commit :

1. Mettre à jour l'`AGENTS.md` concerné. Un piège rencontré va dans sa
   section « Pièges » ; une limite assumée, dans « Lacunes connues » ou « Dette
   connue ».
2. Mettre à jour `README.md` s'il décrit ce qui a changé (architecture,
   commandes, état du projet).
