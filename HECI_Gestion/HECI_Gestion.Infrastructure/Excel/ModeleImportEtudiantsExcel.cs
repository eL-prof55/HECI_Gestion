using HECI_Gestion.Application.Etudiants.Import;

namespace HECI_Gestion.Infrastructure.Excel;

public sealed class ModeleImportEtudiantsExcel : IModeleImportEtudiantsExcel
{
    public const int NumeroLigneDesTitres = 4;

    private static readonly double[] LargeursDesColonnes = { 16, 18, 24, 8, 18, 18, 16, 15, 15, 26, 22, 14 };

    public byte[] Generer()
    {
        var feuille = new FeuilleExcel("Étudiants", LargeursDesColonnes) { NumeroLigneAFiger = NumeroLigneDesTitres };

        feuille.AjouterLigne(CelluleExcel.DeTexte("HECI — Modèle d'import des étudiants", StyleCelluleExcel.Titre));
        feuille.AjouterLigne(CelluleExcel.DeTexte(
            "Une ligne par étudiant. Obligatoires : Matricule, Nom, Prénoms, Sexe (M ou F). Date de naissance au format JJ/MM/AAAA. Ne modifiez pas les titres."));
        feuille.AjouterLigne(CelluleExcel.Vide());
        feuille.AjouterLigne(ColonnesImportEtudiants.ColonnesDuModele
            .Select(colonne => CelluleExcel.DeTexte(colonne.TitreDansLeModele, StyleCelluleExcel.EnTete))
            .ToArray());

        return ClasseurExcel.Ecrire(feuille);
    }
}
