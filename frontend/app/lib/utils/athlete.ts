/**
 * Données d'athlète prêtes à afficher.
 */
import type {AthleteDto} from "../types/AthleteDto";
import type {StatRecapDto} from "../types/StatRecapDto";

const EMPTY_STATS: StatRecapDto = {
  snatch: null,
  cj: null,
  total: null,
  iwf: null,
  bodyWeight: null,
  serie: null,
  category: null,
};

/**
 * Meilleures et dernières performances, toujours définies.
 *
 * L'API peut renvoyer `lastStats` / `bestStats` à `null` : on expose des
 * objets vides pour que les templates lisent leurs champs sans garde.
 */
export function getAthleteStats(athlete: AthleteDto): {
  best: StatRecapDto;
  last: StatRecapDto;
} {
  return {
    best: athlete.bestStats ?? EMPTY_STATS,
    last: athlete.lastStats ?? EMPTY_STATS,
  };
}

/**
 * Prénom et nom d'un nom complet Scoresheet, qui écrit le nom en capitales
 * (« Bastien BONNAMANT »). Sans mot en capitales, tout est dans `firstName`.
 */
export function splitFullName(fullName: string): {
  firstName: string;
  lastName: string;
} {
  const words = fullName.trim().split(/\s+/);
  const isUpper = (word: string): boolean =>
    /\p{L}/u.test(word) && word === word.toLocaleUpperCase("fr-FR");
  const firstUpper = words.findIndex(isUpper);
  if (firstUpper <= 0) {
    return firstUpper === 0
      ? {firstName: "", lastName: words.join(" ")}
      : {firstName: words.join(" "), lastName: ""};
  }
  return {
    firstName: words.slice(0, firstUpper).join(" "),
    lastName: words.slice(firstUpper).join(" "),
  };
}
