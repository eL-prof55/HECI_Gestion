using System.Globalization;
using HECI_Gestion.Domain.Common;

namespace HECI_Gestion.Application.Etudiants.Import;

public static class LectureValeursExcel
{
    private static readonly string[] FormatsDeDateAcceptes = { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy", "yyyy-MM-dd", "dd.MM.yyyy" };

    private const double PremierNumeroDeDateExcelAccepte = 1;
    private const double DernierNumeroDeDateExcelAccepte = 2958465;

    public sealed record DateLue(DateTime? Date, string? Erreur);

    /// <summary>
    /// Excel enregistre une date soit comme un numéro de jour (46000 = 08/12/2025), soit comme du texte saisi.
    /// </summary>
    public static DateLue LireDate(string? valeurDeLaCellule)
    {
        if (string.IsNullOrWhiteSpace(valeurDeLaCellule))
            return new DateLue(null, null);

        var texte = valeurDeLaCellule.Trim();

        if (double.TryParse(texte, NumberStyles.Float, CultureInfo.InvariantCulture, out var numeroDeJourExcel)
            && numeroDeJourExcel is >= PremierNumeroDeDateExcelAccepte and <= DernierNumeroDeDateExcelAccepte)
            return new DateLue(DateTime.FromOADate(numeroDeJourExcel).Date, null);

        if (DateTime.TryParseExact(texte, FormatsDeDateAcceptes, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateSaisie))
            return new DateLue(dateSaisie.Date, null);

        return new DateLue(null, $"Date de naissance « {texte} » illisible : utilisez le format JJ/MM/AAAA.");
    }

    /// <summary>Accepte M, F, Masculin, Féminin, Homme, Femme. Toute autre valeur est laissée telle quelle et refusée par l'entité.</summary>
    public static string LireSexe(string? valeurDeLaCellule)
    {
        var sexeSimplifie = TexteRecherche.Normaliser(valeurDeLaCellule);
        return sexeSimplifie switch
        {
            "M" or "MASCULIN" or "HOMME" or "H" => "M",
            "F" or "FEMININ" or "FEMME" => "F",
            _ => valeurDeLaCellule?.Trim() ?? string.Empty
        };
    }

    public static string? TexteOuNull(string? valeurDeLaCellule)
        => string.IsNullOrWhiteSpace(valeurDeLaCellule) ? null : valeurDeLaCellule.Trim();
}
