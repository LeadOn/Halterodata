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
