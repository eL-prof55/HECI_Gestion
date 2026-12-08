using System.Globalization;
using System.Text.RegularExpressions;

namespace HECI_Gestion.Presentation.Commun;

public static class SaisieNombre
{
    private static readonly Regex EspacesEtSeparateurs = new(@"[\s  ]", RegexOptions.Compiled);

    /// <summary>Accepte "150000", "150 000" ou "150 000" (espace insécable).</summary>
    public static bool EssayerLireMontant(string? texteSaisi, out int montant)
    {
        montant = 0;
        if (string.IsNullOrWhiteSpace(texteSaisi))
            return false;

        var texteSansEspaces = EspacesEtSeparateurs.Replace(texteSaisi, string.Empty);
        return int.TryParse(texteSansEspaces, NumberStyles.None, CultureInfo.InvariantCulture, out montant);
    }

    /// <summary>Accepte "1,5" ou "1.5" et renvoie la valeur en centièmes (150).</summary>
    public static bool EssayerLireDecimalEnCentiemes(string? texteSaisi, out int valeurEnCentiemes)
    {
        valeurEnCentiemes = 0;
        if (string.IsNullOrWhiteSpace(texteSaisi))
            return false;

        var texteNormalise = EspacesEtSeparateurs.Replace(texteSaisi, string.Empty).Replace(',', '.');
        if (!decimal.TryParse(texteNormalise, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var valeur))
            return false;

        valeurEnCentiemes = (int)Math.Round(valeur * 100m, MidpointRounding.AwayFromZero);
        return true;
    }

    public static bool EssayerLireEntier(string? texteSaisi, out int valeur)
    {
        valeur = 0;
        return !string.IsNullOrWhiteSpace(texteSaisi)
               && int.TryParse(texteSaisi.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out valeur);
    }
}
