using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Filieres;

public sealed class FiliereService : IFiliereService
{
    private readonly IFiliereRepository _repository;
    private readonly IAuditService _auditService;
    private readonly IClock _clock;
    private readonly ICurrentUser _currentUser;

    public FiliereService(
        IFiliereRepository repository,
        IAuditService auditService,
        IClock clock,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _auditService = auditService;
        _clock = clock;
        _currentUser = currentUser;
    }

    public async Task<Result<Filiere>> CreerAsync(
        Guid pantheonId, string code, string libelle, CancellationToken cancellationToken = default)
    {
        if (await _repository.ExistsAsync(pantheonId, code ?? string.Empty, null, cancellationToken))
            return Result.Failure<Filiere>(Error.Conflict("Une filière avec ce code existe déjà dans ce Panthéon."));

        Filiere filiere;
        try
        {
            filiere = Filiere.Creer(pantheonId, code!, libelle);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure<Filiere>(ErreursDomaine.VersErreur(exception));
        }

        filiere.MarkAsCreated(_currentUser.UserId, _clock.UtcNow);

        await _repository.AddAsync(filiere, cancellationToken);

        await _auditService.EnregistrerAsync(
            "Filiere.Creer",
            "Filiere",
            filiere.Id.ToString(),
            nouvellesValeurs: new { filiere.Code, filiere.Libelle, filiere.PantheonId },
            cancellationToken: cancellationToken);

        return Result.Success(filiere);
    }

    public async Task<Result> ModifierAsync(
        Guid id, string code, string libelle, CancellationToken cancellationToken = default)
    {
        var filiere = await _repository.GetByIdAsync(id, cancellationToken);
        if (filiere is null)
            return Result.Failure(Error.NotFound("Filière introuvable."));

        if (await _repository.ExistsAsync(filiere.PantheonId, code ?? string.Empty, filiere.Id, cancellationToken))
            return Result.Failure(Error.Conflict("Une autre filière utilise déjà ce code dans ce Panthéon."));

        var anciennesValeurs = new { filiere.Code, filiere.Libelle };

        try
        {
            filiere.Modifier(code!, libelle);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure(ErreursDomaine.VersErreur(exception));
        }

        filiere.MarkAsUpdated(_currentUser.UserId, _clock.UtcNow);

        await _repository.UpdateAsync(filiere, cancellationToken);

        await _auditService.EnregistrerAsync(
            "Filiere.Modifier",
            "Filiere",
            id.ToString(),
            anciennesValeurs: anciennesValeurs,
            nouvellesValeurs: new { filiere.Code, filiere.Libelle },
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DesactiverAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filiere = await _repository.GetByIdAsync(id, cancellationToken);
        if (filiere is null)
            return Result.Failure(Error.NotFound("Filière introuvable."));

        filiere.Desactiver();
        filiere.MarkAsUpdated(_currentUser.UserId, _clock.UtcNow);

        await _repository.UpdateAsync(filiere, cancellationToken);

        await _auditService.EnregistrerAsync("Filiere.Desactiver", "Filiere", id.ToString(),
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ReactiverAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filiere = await _repository.GetByIdAsync(id, cancellationToken);
        if (filiere is null)
            return Result.Failure(Error.NotFound("Filière introuvable."));

        filiere.Reactiver();
        filiere.MarkAsUpdated(_currentUser.UserId, _clock.UtcNow);

        await _repository.UpdateAsync(filiere, cancellationToken);

        await _auditService.EnregistrerAsync("Filiere.Reactiver", "Filiere", id.ToString(),
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    public Task<Filiere?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _repository.GetByIdAsync(id, cancellationToken);

    public Task<IReadOnlyList<Filiere>> GetAllAsync(bool actifsUniquement = true, CancellationToken cancellationToken = default)
        => _repository.GetAllAsync(actifsUniquement, cancellationToken);

    public Task<IReadOnlyList<Filiere>> GetByPantheonAsync(Guid pantheonId, CancellationToken cancellationToken = default)
        => _repository.GetByPantheonAsync(pantheonId, cancellationToken);
}
