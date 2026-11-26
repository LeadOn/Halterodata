/**
 * Configuration éditoriale de l'application.
 *
 * Y placer ce qui relève du contenu et non du code. Aucune donnée métier ne
 * doit être codée en dur dans un composant.
 */
export default defineAppConfig({
  /**
   * Photos d'illustration de la fiche athlète. Repérées par la licence, stable
   * d'une base à l'autre, et non par l'identifiant de la base, qui changerait
   * de personne après un réimport.
   */
  athletePhotos: [
    {licenceId: 484251, photo: "/img/athletes/gregoire-aubertin.jpg"},
    {licenceId: 137264, photo: "/img/athletes/bastien-bonnamant.png"},
  ] as AthletePhoto[],
});

export interface AthletePhoto {
  licenceId: number;
  /** Chemin public de la photo d'illustration. */
  photo: string;
}
