using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Application.AnneesScolaires;

public sealed class AnneeScolaireService : IAnneeScolaireService
{
    private readonly IAnneeScolaireRepository _repository;
    private readonly IAuditService _auditService;
    private readonly IClock _clock;
    private readonly ICurrentUser _currentUser;

    public AnneeScolaireService(
        IAnneeScolaireRepository repository,
        IAuditService auditService,
        IClock clock,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _auditService = auditService;
        _clock = clock;
        _currentUser = currentUser;
    }

    public async Task<Result<AnneeScolaire>> CreerAsync(
        string libelle, DateTime dateDebut, DateTime dateFin, CancellationToken cancellationToken = default)
    {
        if (await _repository.ExistsByLibelleAsync(libelle, cancellationToken))
            return Result.Failure<AnneeScolaire>(Error.Conflict("Une année scolaire avec ce libellé existe déjà."));

        AnneeScolaire annee;
        List<Semestre> semestres;
        try
        {
            annee = AnneeScolaire.Creer(libelle, dateDebut, dateFin);
            semestres = new List<Semestre>
            {
                Semestre.Creer(annee.Id, 1, "Semestre 1"),
                Semestre.Creer(annee.Id, 2, "Semestre 2")
            };
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure<AnneeScolaire>(ErreursDomaine.VersErreur(exception));
        }

        var maintenant = _clock.UtcNow;
        annee.MarkAsCreated(_currentUser.UserId, maintenant);
        foreach (var semestre in semestres)
            semestre.MarkAsCreated(_currentUser.UserId, maintenant);

        await _repository.AjouterAvecSemestresAsync(annee, semestres, cancellationToken);

        await _auditService.EnregistrerAsync(
            "AnneeScolaire.Creer",
            "AnneeScolaire",
            annee.Id.ToString(),
            nouvellesValeurs: new { annee.Libelle, annee.DateDebut, annee.DateFin },
            cancellationToken: cancellationToken);

        return Result.Success(annee);
    }

    public async Task<Result> ActiverAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var annee = await _repository.GetByIdAsync(id, cancellationToken);
        if (annee is null)
            return Result.Failure(Error.NotFound("Année scolaire introuvable."));

        if (annee.Statut == StatutAnneeScolaire.Active)
            return Result.Success();

        var ancienneAnneeActive = await _repository.GetActiveAsync(cancellationToken);
        var maintenant = _clock.UtcNow;

        try
        {
            if (ancienneAnneeActive is not null)
            {
                ancienneAnneeActive.Cloturer();
                ancienneAnneeActive.MarkAsUpdated(_currentUser.UserId, maintenant);
            }

            annee.Activer();
            annee.MarkAsUpdated(_currentUser.UserId, maintenant);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure(ErreursDomaine.VersErreur(exception));
        }

        await _repository.RemplacerAnneeActiveAsync(ancienneAnneeActive, annee, cancellationToken);

        await _auditService.EnregistrerAsync(
            "AnneeScolaire.Activer",
            "AnneeScolaire",
            id.ToString(),
            nouvellesValeurs: new { AncienneAnneeCloturee = ancienneAnneeActive?.Libelle },
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    public async Task<Result> CloturerAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var annee = await _repository.GetByIdAsync(id, cancellationToken);
        if (annee is null)
            return Result.Failure(Error.NotFound("Année scolaire introuvable."));

        annee.Cloturer();
        annee.MarkAsUpdated(_currentUser.UserId, _clock.UtcNow);
        await _repository.UpdateAsync(annee, cancellationToken);

        await _auditService.EnregistrerAsync("AnneeScolaire.Cloturer", "AnneeScolaire", id.ToString(),
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeverrouillerAsync(Guid id, string motif, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.EstAdministrateur)
            return Result.Failure(Error.Forbidden(MessagesErreur.ActionReserveeAdministrateur));

        var annee = await _repository.GetByIdAsync(id, cancellationToken);
        if (annee is null)
            return Result.Failure(Error.NotFound("Année scolaire introuvable."));

        try
        {
            annee.Deverrouiller(motif);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure(ErreursDomaine.VersErreur(exception));
        }

        annee.MarkAsUpdated(_currentUser.UserId, _clock.UtcNow);
        await _repository.UpdateAsync(annee, cancellationToken);

        await _auditService.EnregistrerAsync(
            "AnneeScolaire.Deverrouiller",
            "AnneeScolaire",
            id.ToString(),
            motif: motif,
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    public Task<AnneeScolaire?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _repository.GetByIdAsync(id, cancellationToken);

    public Task<AnneeScolaire?> GetAnneeActiveAsync(CancellationToken cancellationToken = default)
        => _repository.GetActiveAsync(cancellationToken);

    public Task<IReadOnlyList<AnneeScolaire>> GetAllAsync(CancellationToken cancellationToken = default)
        => _repository.GetAllAsync(cancellationToken);
}
