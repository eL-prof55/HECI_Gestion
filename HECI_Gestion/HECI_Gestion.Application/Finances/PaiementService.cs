using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Finances;

public sealed class PaiementService : IPaiementService
{
    private readonly IPaiementRepository _repository;
    private readonly IInscriptionRepository _inscriptionRepository;
    private readonly IAuditService _auditService;
    private readonly IClock _clock;
    private readonly ICurrentUser _currentUser;

    public PaiementService(
        IPaiementRepository repository,
        IInscriptionRepository inscriptionRepository,
        IAuditService auditService,
        IClock clock,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _inscriptionRepository = inscriptionRepository;
        _auditService = auditService;
        _clock = clock;
        _currentUser = currentUser;
    }

    public async Task<Result<Paiement>> EnregistrerAsync(
        Guid inscriptionId,
        int montant,
        DateTime datePaiement,
        string? reference = null,
        string? commentaire = null,
        CancellationToken cancellationToken = default)
    {
        var inscription = await _inscriptionRepository.GetByIdAsync(inscriptionId, cancellationToken);
        if (inscription is null)
            return Result.Failure<Paiement>(Error.NotFound(MessagesErreur.InscriptionIntrouvable));

        if (inscription.EstAnnulee)
            return Result.Failure<Paiement>(Error.Conflict(MessagesErreur.InscriptionAnnulee));

        if (inscription.AnneeScolaire is { EstModifiable: false })
            return Result.Failure<Paiement>(Error.Conflict(MessagesErreur.AnneeVerrouillee));

        Paiement paiement;
        try
        {
            paiement = Paiement.Creer(inscriptionId, montant, datePaiement, reference, commentaire);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure<Paiement>(ErreursDomaine.VersErreur(exception));
        }

        paiement.MarkAsCreated(_currentUser.UserId, _clock.UtcNow);

        await _repository.AddAsync(paiement, cancellationToken);

        await _auditService.EnregistrerAsync(
            "Paiement.Enregistrer",
            "Paiement",
            paiement.Id.ToString(),
            nouvellesValeurs: new { paiement.InscriptionId, paiement.Montant, paiement.DatePaiement, paiement.Reference },
            cancellationToken: cancellationToken);

        return Result.Success(paiement);
    }

    public async Task<Result> AnnulerAsync(Guid paiementId, string motif, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.EstAdministrateur || _currentUser.UserId is null)
            return Result.Failure(Error.Forbidden(MessagesErreur.ActionReserveeAdministrateur));

        var paiement = await _repository.GetByIdAsync(paiementId, cancellationToken);
        if (paiement is null)
            return Result.Failure(Error.NotFound("Paiement introuvable."));

        if (!paiement.EstValide)
            return Result.Failure(Error.Conflict("Ce paiement est déjà annulé."));

        var inscription = await _inscriptionRepository.GetByIdAsync(paiement.InscriptionId, cancellationToken);
        if (inscription?.AnneeScolaire is { EstModifiable: false })
            return Result.Failure(Error.Conflict(MessagesErreur.AnneeVerrouillee));

        var maintenant = _clock.UtcNow;
        try
        {
            paiement.Annuler(_currentUser.UserId.Value, motif, maintenant);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure(ErreursDomaine.VersErreur(exception));
        }

        paiement.MarkAsUpdated(_currentUser.UserId, maintenant);

        await _repository.UpdateAsync(paiement, cancellationToken);

        await _auditService.EnregistrerAsync(
            "Paiement.Annuler",
            "Paiement",
            paiementId.ToString(),
            anciennesValeurs: new { paiement.Montant },
            motif: motif,
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    public Task<IReadOnlyList<Paiement>> GetByInscriptionAsync(Guid inscriptionId, CancellationToken cancellationToken = default)
        => _repository.GetByInscriptionAsync(inscriptionId, cancellationToken);

    public Task<IReadOnlyList<Paiement>> GetRecentsAsync(int nombreMaximum = 500, CancellationToken cancellationToken = default)
        => _repository.GetRecentsAsync(nombreMaximum, cancellationToken);

    public async Task<int> GetTotalPayeAsync(Guid inscriptionId, CancellationToken cancellationToken = default)
    {
        var paiements = await _repository.GetByInscriptionAsync(inscriptionId, cancellationToken);
        return paiements
            .Where(paiement => paiement.EstValide)
            .Sum(paiement => paiement.Montant);
    }
}
