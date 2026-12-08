using System.Globalization;

namespace HECI_Gestion.Domain.ValueObjects;

/// <summary>Montant en FCFA, stocké en entier (pas de décimales).</summary>
public sealed class Montant : IEquatable<Montant>
{
    private static readonly CultureInfo CultureFrancaise = CultureInfo.GetCultureInfo("fr-FR");

    public int Valeur { get; }

    private Montant(int valeur)
    {
        if (valeur < 0)
            throw new ArgumentOutOfRangeException(nameof(valeur), "Un montant ne peut pas être négatif.");
        Valeur = valeur;
    }

    public static Montant Zero => new(0);

    public static Montant From(int valeur) => new(valeur);

    public static Montant operator +(Montant a, Montant b) => new(a.Valeur + b.Valeur);

    // Règle existante conservée : une soustraction ne descend jamais sous zéro.
    public static Montant operator -(Montant a, Montant b)
    {
        var result = a.Valeur - b.Valeur;
        return result < 0 ? Zero : new(result);
    }

    public static bool operator >(Montant a, Montant b) => a.Valeur > b.Valeur;
    public static bool operator <(Montant a, Montant b) => a.Valeur < b.Valeur;
    public static bool operator >=(Montant a, Montant b) => a.Valeur >= b.Valeur;
    public static bool operator <=(Montant a, Montant b) => a.Valeur <= b.Valeur;

    public bool Equals(Montant? other) => other is not null && Valeur == other.Valeur;
    public override bool Equals(object? obj) => obj is Montant other && Equals(other);
    public override int GetHashCode() => Valeur.GetHashCode();
    public override string ToString() => $"{Valeur.ToString("N0", CultureFrancaise)} FCFA";
}
