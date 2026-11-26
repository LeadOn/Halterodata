<p align="center">
    <img src="./frontend/public/favicon.svg" width="128" alt="Halterodata logo" />
</p>

<h1 align="center">Halterodata</h1>

<p align="center">
  Browse French weightlifting results: athletes, competitions, and every
  snatch and clean &amp; jerk attempt.
</p>

<p align="center">
  <a href="https://halterodata.valentinvirot.fr/">Live site</a> ·
  <a href="https://halterodata-api.valentinvirot.fr/swagger">API (Swagger)</a>
</p>

<p align="center"><img src="./frontend/public/img/halterodata-front.png" height="400" alt="Halterodata screenshot" /></p>

<hr>

## What is Halterodata?

Halterodata makes the results of French weightlifting competitions easy to
search and read. The data comes from Scoresheet, the competition software of
the Fédération Française d'Haltérophilie, and is served by the Halterodata API.

The site offers:

- **Home page**: the latest competition in progress and a paginated list of
  about 10,000 competitions.
- **Search**: one search bar for athletes (by name in any order, or licence),
  clubs and competitions, with results in tabs.
- **Athlete page**: age, sex, category and club; the season's bests against
  personal records; a progression chart per season; success rates per lift
  and per attempt; every result with its attempts and rank.
- **Competition page**: detailed results by category and session, ranked by
  total with a podium, each of the three snatch and clean & jerk attempts
  marked as made or missed, and filters by category, athlete, club or licence.
- **Club pages**: a searchable list of clubs; for each club, its athletes
  ranked by IWF points over a season, filterable by sex, and its competitions.
- **Rankings**: figures about the whole database, the best lifters of each
  weight class (by total, IWF points, snatch or clean & jerk), competitions
  per season and the best clubs.

## Repository layout

This repository holds the whole project, front-end and back-end:

```
frontend/   Nuxt 4 web application (SSR, TypeScript, Tailwind CSS v4)
backend/    ASP.NET Core API (.NET 10, EF Core, PostgreSQL), importing from Scoresheet
AGENTS.md   Conventions for contributors and AI coding agents
```

Data flows one way: the API imports results from Scoresheet into PostgreSQL
on demand, serves them, and the front-end displays them. By default the
front-end reads from the hosted API, so you can work on it without running the
back-end.

## Running the front-end

All commands below run from `frontend/`. The required Node version is in
`frontend/.nvmrc`.

```bash
cd frontend
npm ci
npm run dev
```

The site then runs at <http://localhost:3000>. By default it reads from the
hosted API; set `NUXT_PUBLIC_API_BASE_URL` to use another instance (see
`frontend/.env.example`).

### With Docker

The Dockerfile is a multi-stage build that exposes port 3000:

```bash
cd frontend
docker build -t halterodata-front .
docker run -p 3000:3000 halterodata-front
```

### Quality checks

| Command                | Purpose                                     |
| ---------------------- | ------------------------------------------- |
| `npm run lint`         | ESLint (Nuxt config + project rules)        |
| `npm run format:check` | Prettier, including Tailwind class ordering |
| `npm run typecheck`    | `vue-tsc` in strict mode                    |
| `npm test`             | Vitest (Nuxt environment)                   |
| `npm run build`        | Production build                            |

There is no CI yet: run them all before pushing, `main` must stay green.

```bash
npm run lint && npm run format:check && npm run typecheck && npm test && npm run build
```

## Running the back-end

Commands run from `backend/`, with the .NET SDK pinned in `backend/global.json`.
The API needs a PostgreSQL database, given through `DB_CONNECTION_STRING`
(`Host=…;Port=5432;Database=…;Username=…;Password=…`). Create its schema with
`dotnet ef database update` (see `backend/AGENTS.md`).

```bash
cd backend
dotnet build Halterodata-POC.API.sln
dotnet test Halterodata-POC.API.sln
DB_CONNECTION_STRING="<PostgreSQL connection string>" dotnet run --project Halterodata-POC.Presentation
```

The API then runs at <http://localhost:5184>, with Swagger at `/swagger` and a
health check at `/health`. To point the front-end at it, set
`NUXT_PUBLIC_API_BASE_URL=http://localhost:5184`. Browsers may only call it
from the origins listed in `Cors:AllowedOrigins` (`appsettings*.json`,
overridable through the environment).

Before pushing, the build must pass with no warning and the tests (xUnit, on an
in-memory SQLite database) must be green.

### Importing data from Scoresheet

The API reads Scoresheet itself, on demand, through an admin route protected
by the `ADMIN_API_KEY` environment variable (without it, the route does not
exist):

```bash
curl -X POST -H "X-Api-Key: $ADMIN_API_KEY" "http://localhost:5184/admin/import?season=9&after=12045"
curl -H "X-Api-Key: $ADMIN_API_KEY" "http://localhost:5184/admin/import/<id returned above>"
```

`season` may be repeated; `after` limits the results read to closed competitions
with a greater Scoresheet identifier (0 reads them all). The import runs in the
background, one at a time; the second call reports its progress, the pages it
could not read and the lines it rejected.

With `Sync__Enabled=true`, the API also synchronises every day at 04:00 (Paris
time, see `Sync:DailyAt`): it discovers new seasons, then imports the current
season, and any season with a recent open competition, from its oldest open
competition onward. `POST /admin/sync` runs it at once.

## Contributing

Conventions live in [`AGENTS.md`](AGENTS.md) files, written in French and read
by most AI coding agents (Codex, Cursor, GitHub Copilot…):

- [`AGENTS.md`](AGENTS.md): rules shared by the whole repository.
- [`frontend/AGENTS.md`](frontend/AGENTS.md): front-end architecture, data
  flow, known API pitfalls and coding rules.
- [`backend/AGENTS.md`](backend/AGENTS.md): layered architecture, CQRS flow,
  API contract, database and StyleCop rules.

`CLAUDE.md` files only import their sibling `AGENTS.md` for Claude Code. Edit
the `AGENTS.md` files, never the `CLAUDE.md` ones.

## Can I use it for my own project?

If this repository is public, you can clone or fork it for your own website.
Just credit me somewhere on your site as a thanks for my work :)

If you have any questions, you can contact me through my
[portfolio](https://www.valentinvirot.fr). Have fun!
