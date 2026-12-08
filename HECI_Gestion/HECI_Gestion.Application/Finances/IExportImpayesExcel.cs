namespace HECI_Gestion.Application.Finances;

public interface IExportImpayesExcel
{
    /// <summary>Produit un classeur .xlsx contenant toutes les lignes du résultat (pas seulement la page affichée).</summary>
    byte[] Generer(ResultatSituationFinanciere resultat, string descriptionDesFiltres, DateTime dateExport);
}
