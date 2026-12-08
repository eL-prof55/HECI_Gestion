using System.Globalization;
using System.Text;

namespace HECI_Gestion.Domain.Common;

public static class TexteRecherche
{
    public static string Normaliser(string? texte)
    {
        if (string.IsNullOrWhiteSpace(texte))
            return string.Empty;

        var texteDecompose = texte.Trim().Normalize(NormalizationForm.FormD);
        var texteSansAccents = new StringBuilder(texteDecompose.Length);

        foreach (var caractere in texteDecompose)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caractere) != UnicodeCategory.NonSpacingMark)
                texteSansAccents.Append(caractere);
        }

        return texteSansAccents
            .ToString()
            .Normalize(NormalizationForm.FormC)
            .ToUpperInvariant()
            .Replace("Œ", "OE")
            .Replace("Æ", "AE");
    }
}
