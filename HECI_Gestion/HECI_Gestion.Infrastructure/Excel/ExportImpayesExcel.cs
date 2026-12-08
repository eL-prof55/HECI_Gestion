using HECI_Gestion.Application.Finances;

namespace HECI_Gestion.Infrastructure.Excel;

public sealed class ExportImpayesExcel : IExportImpayesExcel
{
    public const int NumeroLigneEnTete = 5;

    private static readonly string[] TitresDesColonnes =
    {
        "Matricule", "Nom", "Prénoms", "Téléphone", "Panthéon", "Filière", "Niveau",
        "Montant attendu", "Montant payé", "Reste à payer", "Trop-perçu", "Situation"
    };

    private static readonly double[] LargeursDesColonnes = { 16, 18, 24, 14, 14, 22, 12, 16, 16, 16, 13, 18 };

    public byte[] Generer(ResultatSituationFinanciere resultat, string descriptionDesFiltres, DateTime dateExport)
    {
        var feuille = new FeuilleExcel("Impayés", LargeursDesColonnes) { NumeroLigneAFiger = NumeroLigneEnTete };

        feuille.AjouterLigne(CelluleExcel.DeTexte("HECI — Situation financière des étudiants", StyleCelluleExcel.Titre));
        feuille.AjouterLigne(CelluleExcel.DeTexte(descriptionDesFiltres));
        feuille.AjouterLigne(CelluleExcel.DeTexte($"Exporté le {dateExport:dd/MM/yyyy à HH:mm} · {resultat.Lignes.Count} étudiant(s)"));
        feuille.AjouterLigne(CelluleExcel.Vide());
        feuille.AjouterLigne(TitresDesColonnes.Select(titre => CelluleExcel.DeTexte(titre, StyleCelluleExcel.EnTete)).ToArray());

        foreach (var ligne in resultat.Lignes)
        {
            feuille.AjouterLigne(
                CelluleExcel.DeTexte(ligne.Matricule),
                CelluleExcel.DeTexte(ligne.Nom),
                CelluleExcel.DeTexte(ligne.Prenoms),
                CelluleExcel.DeTexte(ligne.Telephone),
                CelluleExcel.DeTexte(ligne.Pantheon),
                CelluleExcel.DeTexte(ligne.Filiere),
                CelluleExcel.DeTexte(ligne.Niveau),
                CelluleExcel.DeMontant(ligne.MontantAttendu),
                CelluleExcel.DeMontant(ligne.MontantPaye),
                CelluleExcel.DeMontant(ligne.ResteAPayer),
                CelluleExcel.DeMontant(ligne.TropPercu),
                CelluleExcel.DeTexte(ligne.StatutFinancier));
        }

        feuille.AjouterLigne(
            CelluleExcel.DeTexte("TOTAL", StyleCelluleExcel.TexteGras),
            CelluleExcel.Vide(), CelluleExcel.Vide(), CelluleExcel.Vide(),
            CelluleExcel.Vide(), CelluleExcel.Vide(), CelluleExcel.Vide(),
            CelluleExcel.DeMontant(resultat.TotalAttendu, StyleCelluleExcel.MontantGras),
            CelluleExcel.DeMontant(resultat.TotalPaye, StyleCelluleExcel.MontantGras),
            CelluleExcel.DeMontant(resultat.TotalResteAPayer, StyleCelluleExcel.MontantGras));

        return ClasseurExcel.Ecrire(feuille);
    }
}
