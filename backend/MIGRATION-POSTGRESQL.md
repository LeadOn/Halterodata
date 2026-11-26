# Passage de SQL Server à PostgreSQL

Procédure ponctuelle pour transférer la base de production. À supprimer une
fois la bascule faite.

> **Non testée de bout en bout** : elle a été écrite sans SQL Server ni
> PostgreSQL disponibles. La dérouler d'abord sur une copie et comparer les
> comptages (étape 5) avant de toucher à la production.

## Ce qui change

- Le code ne parle plus qu'à PostgreSQL (Npgsql). `DB_CONNECTION_STRING`
  prend désormais une chaîne PostgreSQL :
  `Host=<hôte>;Port=5432;Database=halterodata;Username=<utilisateur>;Password=<mot de passe>`.
- Les migrations SQL Server sont remplacées par `Initial_PostgreSQL`, qui crée
  directement le schéma durci (clés uniques, `numeric` pour les poids et l'IWF,
  dates en `date`). `Athlete_Birth_Year` remplace ensuite la date de naissance,
  jamais renseignée, par l'année de naissance que donne Scoresheet.
- Tables et colonnes passent en snake_case minuscule : `Athlete` devient
  `athlete`, `Competition` devient `competition`, `CompetitionDetail` devient
  `competition_detail`, `Season` devient `season`. Les colonnes gardent leur
  nom (`full_name`, `scoresheet_id`…).
- **Les identifiants sont conservés** : ils figurent dans les URL du site
  (`/athlete/4210`) et dans les athlètes épinglés du front
  (`frontend/app/app.config.ts`). D'où un transfert des données plutôt qu'un
  ré-import depuis Scoresheet, qui attribuerait de nouveaux identifiants.

## 1. Vérifier les données SQL Server

Chaque requête doit revenir vide : sinon le chargement échouera sur une clé
unique ou une colonne trop courte. En lecture seule.

```sql
-- Doublons sur les futures clés uniques.
SELECT scoresheet_id, COUNT(*) FROM [Competition] GROUP BY scoresheet_id HAVING COUNT(*) > 1;
SELECT scoresheet_id, COUNT(*) FROM [Season] GROUP BY scoresheet_id HAVING COUNT(*) > 1;
SELECT licence_id, COUNT(*) FROM [Athlete] GROUP BY licence_id HAVING COUNT(*) > 1;
SELECT competition_id, athlete_id, COUNT(*) FROM [CompetitionDetail]
GROUP BY competition_id, athlete_id HAVING COUNT(*) > 1;

-- Valeurs trop longues pour les colonnes réduites.
SELECT id, country_code FROM [CompetitionDetail] WHERE LEN(country_code) > 5;
SELECT id, serie FROM [CompetitionDetail] WHERE LEN(serie) > 100;
SELECT id, category FROM [CompetitionDetail] WHERE LEN(category) > 100;

-- Hors des bornes de numeric(6,2) et numeric(7,3).
SELECT id, body_weight FROM [CompetitionDetail] WHERE ABS(body_weight) >= 10000;
SELECT id, iwf FROM [CompetitionDetail] WHERE ABS(iwf) >= 10000;
```

En cas de doublons, décider à la main de la ligne à garder. Pour un athlète
en double, rattacher d'abord ses résultats à celui que l'on garde.

## 2. Créer le schéma PostgreSQL

Sur une base vide, depuis `backend/`, **jusqu'à `Initial_PostgreSQL` seulement** :
son schéma a encore la colonne `birth_date`, que pgloader va remplir.

```bash
DB_CONNECTION_STRING="Host=…;Database=halterodata;Username=…;Password=…" \
  dotnet ef database update Initial_PostgreSQL --project Halterodata-POC.Persistence --startup-project Halterodata-POC.Persistence
```

## 3. Copier les données avec pgloader

[pgloader](https://pgloader.readthedocs.io) lit SQL Server et écrit dans les
tables créées à l'étape 2. Il existe en image Docker (`dimitri/pgloader`).
Fichier `transfer.load` :

```
LOAD DATABASE
     FROM mssql://<utilisateur>:<mot de passe>@<hôte>:1433/<base>
     INTO postgresql://<utilisateur>:<mot de passe>@<hôte>:5432/halterodata

WITH data only, truncate, disable triggers, reset sequences, snake_case identifiers

EXCLUDING TABLE NAMES LIKE '__EFMigrationsHistory' IN SCHEMA 'dbo'

ALTER SCHEMA 'dbo' RENAME TO 'public';
```

```bash
pgloader transfer.load
```

- `data only` : le schéma vient de la migration EF, pgloader ne fait que copier.
- `snake_case identifiers` : `CompetitionDetail` vise `competition_detail`.
- `disable triggers` : charge les tables sans se soucier de l'ordre des clés
  étrangères. Il faut un rôle **superutilisateur** PostgreSQL pour cette étape.
- `reset sequences` : les identités repartent après le plus grand identifiant
  copié.
- Encoder en URL les caractères spéciaux des mots de passe (`@` devient `%40`…).

## 4. Corriger les données copiées

```sql
-- Filet de sécurité si reset sequences n'a pas joué : chaque identité repart après le maximum.
SELECT setval(pg_get_serial_sequence('athlete', 'id'), COALESCE(MAX(id), 1)) FROM athlete;
SELECT setval(pg_get_serial_sequence('season', 'id'), COALESCE(MAX(id), 1)) FROM season;
SELECT setval(pg_get_serial_sequence('competition', 'id'), COALESCE(MAX(id), 1)) FROM competition;
SELECT setval(pg_get_serial_sequence('competition_detail', 'id'), COALESCE(MAX(id), 1)) FROM competition_detail;
```

Puis appliquer les migrations suivantes : `birth_date` disparaît (elle ne
contenait que la valeur par défaut de .NET) au profit de `birth_year`.

```bash
DB_CONNECTION_STRING="…" dotnet ef database update \
  --project Halterodata-POC.Persistence --startup-project Halterodata-POC.Persistence
```

## 5. Vérifier

Les comptages doivent être identiques des deux côtés :

```sql
-- SQL Server
SELECT (SELECT COUNT(*) FROM [Athlete]), (SELECT COUNT(*) FROM [Season]),
       (SELECT COUNT(*) FROM [Competition]), (SELECT COUNT(*) FROM [CompetitionDetail]);

-- PostgreSQL
SELECT (SELECT COUNT(*) FROM athlete), (SELECT COUNT(*) FROM season),
       (SELECT COUNT(*) FROM competition), (SELECT COUNT(*) FROM competition_detail);
```

Puis lancer l'API sur la nouvelle base et comparer, avec l'ancienne API, quelques
réponses : un athlète épinglé (`/Athlete/4210`), une compétition récente et
la première page de `/Competition`.

## 6. Basculer

1. Déployer l'API avec la nouvelle `DB_CONNECTION_STRING`.
2. Faire tourner l'import suivant sur PostgreSQL : il doit mettre à jour les
   lignes existantes sans en créer en double.
3. Garder la base SQL Server en lecture seule quelque temps, puis supprimer ce
   fichier.
