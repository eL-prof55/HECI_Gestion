namespace HECI_Gestion.Application.Notes;

/// <summary>Une ligne par matière offerte à la classe de l'inscription, avec la note si elle existe.</summary>
public sealed record LigneFeuilleDeNotes(
    Guid MatiereOfferteId,
    string MatiereLibelle,
    int CoefficientEnCentiemes,
    int? NoteSur20EnCentiemes,
    bool EstAbsent,
    string? Appreciation);

public sealed record FeuilleDeNotes(
    IReadOnlyList<LigneFeuilleDeNotes> Lignes,
    decimal? Moyenne,
    bool EstVerrouillee);

public sealed record SaisieNote(
    Guid MatiereOfferteId,
    int? NoteSur20EnCentiemes,
    bool EstAbsent,
    string? Appreciation);
