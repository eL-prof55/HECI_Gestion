namespace HECI_Gestion.Application.Utilisateurs;

public static class ReglesMotDePasse
{
    public const int LongueurMinimale = 8;

    public static string? TrouverErreur(string? motDePasse)
    {
        if (string.IsNullOrWhiteSpace(motDePasse))
            return "Le mot de passe est obligatoire.";

        if (motDePasse.Length < LongueurMinimale)
            return $"Le mot de passe doit contenir au moins {LongueurMinimale} caractères.";

        if (!motDePasse.Any(char.IsLetter) || !motDePasse.Any(char.IsDigit))
            return "Le mot de passe doit contenir au moins une lettre et un chiffre.";

        return null;
    }
}
