/**
 * Empêche le cache SSR de garder une page rendue sans une de ses données.
 *
 * Une page qui affiche `UiErrorState` pour une ressource secondaire répond
 * 200 : sans ce garde, le cache SWR partagé (`routeRules`) la resservirait à
 * tous les visiteurs pendant toute sa durée, alors que l'API n'était
 * indisponible qu'un instant. Nitro ne met pas en cache une réponse ≥ 400 :
 * la page part donc en 503 quand une donnée a manqué au rendu serveur.
 *
 * À appeler dans le `setup` d'une page, après ses `await useAsyncData`.
 */
export function useUncachedOnFailure(failed: () => boolean): void {
  if (!import.meta.server || !failed()) return;
  const event = useRequestEvent();
  if (event) setResponseStatus(event, 503);
}
