/**
 * Essais réussis et tentés, par mouvement. Un essai non tenté ne compte dans
 * aucun des deux.
 */
export interface SuccessCountDto {
  snatchMade: number;
  snatchAttempted: number;
  cjMade: number;
  cjAttempted: number;
}
