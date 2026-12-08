using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;
using HECI_Gestion.Domain.Services;

namespace HECI_Gestion.Application.Finances;

public sealed class SituationFinanciereService : ISituationFinanciereService
{
    private readonly IInscriptionRepository _inscriptionRepository;
    private readonly IPaiementRepository _paiementRepository;
    private readonly ITarifRepository _tarifRepository;

    public SituationFinanciereService(
        IInscriptionRepository inscriptionRepository,
        IPaiementRepository paiementRepository,
        ITarifRepository tarifRepository)
    {
        _inscriptionRepository = inscriptionRepository;
        _paiementRepository = paiementRepository;
        _tarifRepository = tarifRepository;
    }

    public async Task<ResultatSituationFinanciere> RechercherAsync(FiltreSituationFinanciere filtre, CancellationToken cancellationToken = default)
    {
        var inscriptions = await _inscriptionRepository.GetByAnneeAsync(filtre.AnneeScolaireId, cancellationToken);
        var totauxPayes = await _paiementRepository.GetTotauxValidesParInscriptionAsync(filtre.AnneeScolaireId, cancellationToken);
        var tarifsDeLAnnee = await _tarifRepository.GetByAnneeAsync(filtre.AnneeScolaireId, cancellationToken);

        var lignes = inscriptions
            .Where(inscription => !inscription.EstAnnulee)
            .Where(inscription => filtre.PantheonId is null || inscription.Filiere?.PantheonId == filtre.PantheonId)
            .Where(inscription => filtre.FiliereId is null || inscription.FiliereId == filtre.FiliereId)
            .Where(inscription => filtre.NiveauId is null || inscription.NiveauId == filtre.NiveauId)
            .Select(inscription => CreerLigne(
                inscription,
                CalculerSituation(inscription, totauxPayes.GetValueOrDefault(inscription.Id), tarifsDeLAnnee)))
            .Where(ligne => CorrespondAuStatut(ligne.Situation.Statut, filtre.Statut))
            .OrderByDescending(ligne => ligne.ResteAPayer)
            .ThenBy(ligne => ligne.Nom)
            .ThenBy(ligne => ligne.Prenoms)
            .ToList();

        return new ResultatSituationFinanciere(
            lignes,
            lignes.Sum(ligne => (long)(ligne.MontantAttendu ?? 0)),
            lignes.Sum(ligne => (long)ligne.MontantPaye),
            lignes.Sum(ligne => (long)ligne.ResteAPayer));
    }

    public async Task<SituationFinanciere?> GetSituationInscriptionAsync(Guid inscriptionId, CancellationToken cancellationToken = default)
    {
        var inscription = await _inscriptionRepository.GetByIdAsync(inscriptionId, cancellationToken);
        if (inscription is null)
            return null;

        var paiements = await _paiementRepository.GetByInscriptionAsync(inscriptionId, cancellationToken);
        var tarifsDeLAnnee = await _tarifRepository.GetByAnneeAsync(inscription.AnneeScolaireId, cancellationToken);
        var montantPaye = paiements.Where(paiement => paiement.EstValide).Sum(paiement => paiement.Montant);

        return CalculerSituation(inscription, montantPaye, tarifsDeLAnnee);
    }

    /// <summary>Montant attendu : celui conservé dans l'inscription, sinon le tarif en vigueur (anciennes inscriptions).</summary>
    private static SituationFinanciere CalculerSituation(Inscription inscription, int montantPaye, IEnumerable<TarifScolarite> tarifsDeLAnnee)
    {
        var montantAttendu = inscription.MontantAttendu
            ?? SelectionTarif.Trouver(tarifsDeLAnnee, inscription.NiveauId, inscription.FiliereId, inscription.Filiere?.PantheonId)?.Montant;

        return new SituationFinanciere(montantAttendu, montantPaye);
    }

    private static bool CorrespondAuStatut(StatutFinancier statut, FiltreStatutFinancier filtre) => filtre switch
    {
        FiltreStatutFinancier.Impayes => statut != StatutFinancier.Complet,
        FiltreStatutFinancier.NonPaye => statut == StatutFinancier.NonPaye,
        FiltreStatutFinancier.Partiel => statut == StatutFinancier.Partiel,
        FiltreStatutFinancier.Complet => statut == StatutFinancier.Complet,
        _ => true
    };

    private static LigneSituationFinanciere CreerLigne(Inscription inscription, SituationFinanciere situation) => new(
        inscription.Id,
        inscription.EtudiantId,
        inscription.Etudiant?.Matricule ?? string.Empty,
        inscription.Etudiant?.Nom ?? string.Empty,
        inscription.Etudiant?.Prenoms ?? string.Empty,
        inscription.Etudiant?.Telephone1,
        inscription.Filiere?.Pantheon?.Libelle ?? string.Empty,
        inscription.Filiere?.Libelle ?? string.Empty,
        inscription.Niveau?.Libelle ?? string.Empty,
        inscription.AnneeScolaire?.Libelle ?? string.Empty,
        inscription.Statut,
        situation);
}
