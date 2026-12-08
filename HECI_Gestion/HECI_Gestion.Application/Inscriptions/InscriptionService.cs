using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Application.Inscriptions;

public sealed class InscriptionService : IInscriptionService
{
    private readonly IInscriptionRepository _repository;
    private readonly IEtudiantRepository _etudiantRepository;
    private readonly IAnneeScolaireRepository _anneeScolaireRepository;
    private readonly IFiliereRepository _filiereRepository;
    private readonly INiveauRepository _niveauRepository;
    private readonly ITarifRepository _tarifRepository;
    private readonly IAuditService _auditService;
    private readonly IClock _clock;
    private readonly ICurrentUser _currentUser;

    public InscriptionService(
        IInscriptionRepository repository,
        IEtudiantRepository etudiantRepository,
        IAnneeScolaireRepository anneeScolaireRepository,
        IFiliereRepository filiereRepository,
        INiveauRepository niveauRepository,
        ITarifRepository tarifRepository,
        IAuditService auditService,
        IClock clock,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _etudiantRepository = etudiantRepository;
        _anneeScolaireRepository = anneeScolaireRepository;
        _filiereRepository = filiereRepository;
        _niveauRepository = niveauRepository;
        _tarifRepository = tarifRepository;
        _auditService = auditService;
        _clock = clock;
        _currentUser = currentUser;
    }

    public async Task<Result<Inscription>> InscrireNouveauAsync(
        Guid etudiantId, Guid anneeScolaireId, Guid filiereId, Guid niveauId,
        DateTime dateInscription, CancellationToken cancellationToken = default)
    {
        var verification = await VerifierCoherenceAsync(etudiantId, anneeScolaireId, filiereId, niveauId, cancellationToken);
        if (verification.IsFailure)
            return Result.Failure<Inscription>(verification.Error);

        Inscription inscription;
        try
        {
            inscription = Inscription.CreerNouvelle(etudiantId, anneeScolaireId, filiereId, niveauId, dateInscription);
            inscription.DefinirMontantAttendu(await TrouverMontantAppliqueAsync(inscription, verification.Value, cancellationToken));
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure<Inscription>(ErreursDomaine.VersErreur(exception));
        }

        inscription.MarkAsCreated(_currentUser.UserId, _clock.UtcNow);

        await _repository.AddAsync(inscription, cancellationToken);

        await _auditService.EnregistrerAsync(
            "Inscription.Nouvelle", "Inscription", inscription.Id.ToString(),
            nouvellesValeurs: new { etudiantId, anneeScolaireId, filiereId, niveauId, inscription.MontantAttendu },
            cancellationToken: cancellationToken);

        return Result.Success(inscription);
    }

    public async Task<Result<Inscription>> ReinscrireAsync(
        Guid etudiantId, Guid anneeScolaireId, Guid filiereId, Guid niveauId,
        Guid inscriptionPrecedenteId, DateTime dateInscription,
        CancellationToken cancellationToken = default)
    {
        var inscriptionPrecedente = await _repository.GetByIdAsync(inscriptionPrecedenteId, cancellationToken);
        if (inscriptionPrecedente is null)
            return Result.Failure<Inscription>(Error.NotFound("Inscription précédente introuvable."));

        if (inscriptionPrecedente.EtudiantId != etudiantId)
            return Result.Failure<Inscription>(Error.Validation("L'inscription précédente n'appartient pas à cet étudiant."));

        var verification = await VerifierCoherenceAsync(etudiantId, anneeScolaireId, filiereId, niveauId, cancellationToken);
        if (verification.IsFailure)
            return Result.Failure<Inscription>(verification.Error);

        Inscription inscription;
        try
        {
            inscription = Inscription.CreerReinscription(
                etudiantId, anneeScolaireId, filiereId, niveauId,
                inscriptionPrecedenteId, inscriptionPrecedente.NiveauId, dateInscription);
            inscription.DefinirMontantAttendu(await TrouverMontantAppliqueAsync(inscription, verification.Value, cancellationToken));
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure<Inscription>(ErreursDomaine.VersErreur(exception));
        }

        inscription.MarkAsCreated(_currentUser.UserId, _clock.UtcNow);

        await _repository.AddAsync(inscription, cancellationToken);

        await _auditService.EnregistrerAsync(
            "Inscription.Reinscription", "Inscription", inscription.Id.ToString(),
            nouvellesValeurs: new { etudiantId, anneeScolaireId, filiereId, niveauId, inscriptionPrecedenteId },
            cancellationToken: cancellationToken);

        return Result.Success(inscription);
    }

    public async Task<Result> ChangerStatutAsync(Guid id, StatutInscription nouveauStatut, string? motif = null, CancellationToken cancellationToken = default)
    {
        var inscription = await _repository.GetByIdAsync(id, cancellationToken);
        if (inscription is null)
            return Result.Failure(Error.NotFound(MessagesErreur.InscriptionIntrouvable));

        if (inscription.AnneeScolaire is { EstModifiable: false })
            return Result.Failure(Error.Conflict(MessagesErreur.AnneeVerrouillee));

        if (nouveauStatut != StatutInscription.Annulee && inscription.Statut == StatutInscription.Annulee)
        {
            var autreInscription = await _repository.GetNonAnnuleeByEtudiantAndAnneeAsync(
                inscription.EtudiantId, inscription.AnneeScolaireId, cancellationToken);
            if (autreInscription is not null)
                return Result.Failure(Error.Conflict("L'étudiant a déjà une autre inscription pour cette année."));
        }

        if (nouveauStatut == inscription.Statut)
            return Result.Success();

        var ancienStatut = inscription.Statut;
        inscription.ChangerStatut(nouveauStatut);
        inscription.MarkAsUpdated(_currentUser.UserId, _clock.UtcNow);

        await _repository.UpdateAsync(inscription, cancellationToken);

        await _auditService.EnregistrerAsync(
            "Inscription.ChangerStatut", "Inscription", id.ToString(),
            anciennesValeurs: new { Statut = ancienStatut.ToString() },
            nouvellesValeurs: new { Statut = nouveauStatut.ToString() },
            motif: string.IsNullOrWhiteSpace(motif) ? null : motif.Trim(),
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    public Task<Inscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _repository.GetByIdAsync(id, cancellationToken);

    public Task<IReadOnlyList<Inscription>> GetByEtudiantAsync(Guid etudiantId, CancellationToken cancellationToken = default)
        => _repository.GetByEtudiantAsync(etudiantId, cancellationToken);

    public Task<IReadOnlyList<Inscription>> GetRecentesAsync(int nombreMaximum = 500, CancellationToken cancellationToken = default)
        => _repository.GetRecentesAsync(nombreMaximum, cancellationToken);

    private async Task<int?> TrouverMontantAppliqueAsync(Inscription inscription, Filiere filiere, CancellationToken cancellationToken)
    {
        var tarif = await _tarifRepository.GetTarifAsync(
            inscription.AnneeScolaireId, inscription.NiveauId, inscription.FiliereId, filiere.PantheonId, cancellationToken);
        return tarif?.Montant;
    }

    /// <summary>Vérifie les règles d'inscription et renvoie la filière (utile pour le tarif du Panthéon).</summary>
    private async Task<Result<Filiere>> VerifierCoherenceAsync(
        Guid etudiantId, Guid anneeScolaireId, Guid filiereId, Guid niveauId, CancellationToken cancellationToken)
    {
        if (await _etudiantRepository.GetByIdAsync(etudiantId, cancellationToken) is null)
            return Result.Failure<Filiere>(Error.NotFound("Étudiant introuvable."));

        var annee = await _anneeScolaireRepository.GetByIdAsync(anneeScolaireId, cancellationToken);
        if (annee is null)
            return Result.Failure<Filiere>(Error.NotFound("Année scolaire introuvable."));
        if (!annee.EstModifiable)
            return Result.Failure<Filiere>(Error.Conflict(MessagesErreur.AnneeVerrouillee));

        var filiere = await _filiereRepository.GetByIdAsync(filiereId, cancellationToken);
        if (filiere is null || !filiere.EstActive)
            return Result.Failure<Filiere>(Error.Validation("La filière est introuvable ou désactivée."));

        var niveau = await _niveauRepository.GetByIdAsync(niveauId, cancellationToken);
        if (niveau is null || !niveau.EstActif)
            return Result.Failure<Filiere>(Error.Validation("Le niveau est introuvable ou désactivé."));

        var inscriptionExistante = await _repository.GetNonAnnuleeByEtudiantAndAnneeAsync(etudiantId, anneeScolaireId, cancellationToken);
        if (inscriptionExistante is not null)
            return Result.Failure<Filiere>(Error.Conflict("Cet étudiant est déjà inscrit pour cette année scolaire."));

        return Result.Success(filiere);
    }
}
