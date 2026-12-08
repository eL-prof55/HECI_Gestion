using HECI_Gestion.Domain.Enums;
using HECI_Gestion.Domain.Services;

namespace HECI_Gestion.Application.Finances;

public enum FiltreStatutFinancier
{
    Impayes,        // Non payé + Partiel (+ tarif non défini)
    NonPaye,
    Partiel,
    Complet,
    Tous
}

public sealed record FiltreSituationFinanciere(
    Guid AnneeScolaireId,
    Guid? PantheonId = null,
    Guid? FiliereId = null,
    Guid? NiveauId = null,
    FiltreStatutFinancier Statut = FiltreStatutFinancier.Impayes);

public sealed record LigneSituationFinanciere(
    Guid InscriptionId,
    Guid EtudiantId,
    string Matricule,
    string Nom,
    string Prenoms,
    string? Telephone,
    string Pantheon,
    string Filiere,
    string Niveau,
    string AnneeScolaire,
    StatutInscription StatutInscription,
    SituationFinanciere Situation)
{
    public int? MontantAttendu => Situation.MontantAttendu;
    public int MontantPaye => Situation.MontantPaye;
    public int ResteAPayer => Situation.ResteAPayer;
    public int TropPercu => Situation.TropPercu;
    public string StatutFinancier => Situation.LibelleStatut;
}

public sealed record ResultatSituationFinanciere(
    IReadOnlyList<LigneSituationFinanciere> Lignes,
    long TotalAttendu,
    long TotalPaye,
    long TotalResteAPayer);

public interface ISituationFinanciereService
{
    /// <summary>Liste filtrée (impayés par défaut), triée par reste à payer décroissant. Inscriptions annulées exclues.</summary>
    Task<ResultatSituationFinanciere> RechercherAsync(FiltreSituationFinanciere filtre, CancellationToken cancellationToken = default);

    Task<SituationFinanciere?> GetSituationInscriptionAsync(Guid inscriptionId, CancellationToken cancellationToken = default);
}
