using System.Globalization;

namespace HECI_Gestion.Domain.ValueObjects;

/// <summary>Note stockée en centièmes (ex: 14,75 -> 1475).</summary>
public sealed class NoteSur20 : IEquatable<NoteSur20>
{
    public int Centiemes { get; }

    private NoteSur20(int centiemes)
    {
        if (centiemes < 0 || centiemes > 2000)
            throw new ArgumentOutOfRangeException(nameof(centiemes), "La note doit être entre 0 et 20.");

        Centiemes = centiemes;
    }

    public static NoteSur20 From(decimal note)
    {
        var centiemes = (int)Math.Round(note * 100, MidpointRounding.AwayFromZero);
        return new NoteSur20(centiemes);
    }

    public static NoteSur20 FromCentiemes(int centiemes) => new(centiemes);

    /// <summary>
    /// Lit une note saisie au clavier, avec une virgule ou un point,
    /// quelle que soit la langue de Windows.
    /// </summary>
    public static bool EssayerLire(string? texteSaisi, out NoteSur20? note)
    {
        note = null;

        if (string.IsNullOrWhiteSpace(texteSaisi))
            return false;

        var texteNormalise = texteSaisi.Trim().Replace(',', '.');

        if (!decimal.TryParse(texteNormalise, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var valeur))
            return false;

        if (valeur < 0m || valeur > 20m)
            return false;

        note = From(valeur);
        return true;
    }

    public decimal Valeur => Centiemes / 100m;
    public bool Equals(NoteSur20? other) => other is not null && Centiemes == other.Centiemes;
    public override bool Equals(object? obj) => obj is NoteSur20 other && Equals(other);
    public override int GetHashCode() => Centiemes.GetHashCode();
    public override string ToString() => Valeur.ToString("0.00", CultureInfo.InvariantCulture);
}
