namespace HECI_Gestion.Domain.Services;

public sealed record NotePonderee(int? NoteSur20Centiemes, bool EstAbsent, int CoefficientCentiemes);

public static class CalculateurMoyenne
{
    /// <summary>
    /// Règle existante conservée : une matière absente ou sans note
    /// n'entre pas dans la moyenne (voir l'audit, point M11, à faire valider).
    /// </summary>
    public static decimal? Calculer(IEnumerable<NotePonderee> notes)
    {
        decimal totalPoints = 0;
        int totalCoefficients = 0;

        foreach (var note in notes)
        {
            if (note.EstAbsent || !note.NoteSur20Centiemes.HasValue || note.CoefficientCentiemes <= 0)
                continue;

            totalPoints += (decimal)note.NoteSur20Centiemes.Value * note.CoefficientCentiemes;
            totalCoefficients += note.CoefficientCentiemes;
        }

        if (totalCoefficients == 0)
            return null;

        return Math.Round(totalPoints / totalCoefficients / 100m, 2);
    }
}
