using System.Globalization;
using HECI_Gestion.Application.Notes;

namespace HECI_Gestion.Presentation.Views;

/// <summary>Une ligne de la grille de saisie des notes (une matière).</summary>
public sealed class LigneSaisieNote
{
    private static readonly CultureInfo CultureFrancaise = CultureInfo.GetCultureInfo("fr-FR");

    public Guid MatiereOfferteId { get; init; }
    public string MatiereLibelle { get; init; } = string.Empty;
    public string CoefficientAffiche { get; init; } = string.Empty;
    public string NoteSaisie { get; set; } = string.Empty;
    public bool EstAbsent { get; set; }
    public string Appreciation { get; set; } = string.Empty;

    public static LigneSaisieNote DepuisLigneFeuille(LigneFeuilleDeNotes ligne) => new()
    {
        MatiereOfferteId = ligne.MatiereOfferteId,
        MatiereLibelle = ligne.MatiereLibelle,
        CoefficientAffiche = (ligne.CoefficientEnCentiemes / 100m).ToString("0.##", CultureFrancaise),
        NoteSaisie = ligne.NoteSur20EnCentiemes.HasValue
            ? (ligne.NoteSur20EnCentiemes.Value / 100m).ToString("0.##", CultureFrancaise)
            : string.Empty,
        EstAbsent = ligne.EstAbsent,
        Appreciation = ligne.Appreciation ?? string.Empty
    };
}
