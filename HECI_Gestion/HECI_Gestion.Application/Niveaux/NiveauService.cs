using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Niveaux;

public sealed class NiveauService : INiveauService
{
    private readonly INiveauRepository _repository;
    private readonly IAuditService _auditService;
    private readonly IClock _clock;
    private readonly ICurrentUser _currentUser;

    public NiveauService(
        INiveauRepository repository,
        IAuditService auditService,
        IClock clock,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _auditService = auditService;
        _clock = clock;
        _currentUser = currentUser;
    }

    public async Task<Result<Niveau>> CreerAsync(int ordre, string libelle, CancellationToken cancellationToken = default)
    {
        if (await _repository.ExistsByOrdreAsync(ordre, cancellationToken))
            return Result.Failure<Niveau>(Error.Conflict($"Un niveau avec l'ordre {ordre} existe déjà."));

        Niveau niveau;
        try
        {
            niveau = Niveau.Creer(ordre, libelle);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure<Niveau>(ErreursDomaine.VersErreur(exception));
        }

        niveau.MarkAsCreated(_currentUser.UserId, _clock.UtcNow);

        await _repository.AddAsync(niveau, cancellationToken);

        await _auditService.EnregistrerAsync(
            "Niveau.Creer",
            "Niveau",
            niveau.Id.ToString(),
            nouvellesValeurs: new { niveau.Ordre, niveau.Libelle },
            cancellationToken: cancellationToken);

        return Result.Success(niveau);
    }

    public async Task<Result> ModifierAsync(Guid id, string libelle, CancellationToken cancellationToken = default)
    {
        var niveau = await _repository.GetByIdAsync(id, cancellationToken);
        if (niveau is null)
            return Result.Failure(Error.NotFound("Niveau introuvable."));

        try
        {
            niveau.Modifier(libelle);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure(ErreursDomaine.VersErreur(exception));
        }

        niveau.MarkAsUpdated(_currentUser.UserId, _clock.UtcNow);

        await _repository.UpdateAsync(niveau, cancellationToken);

        await _auditService.EnregistrerAsync("Niveau.Modifier", "Niveau", id.ToString(),
            nouvellesValeurs: new { niveau.Libelle },
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DesactiverAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var niveau = await _repository.GetByIdAsync(id, cancellationToken);
        if (niveau is null)
            return Result.Failure(Error.NotFound("Niveau introuvable."));

        niveau.Desactiver();
        niveau.MarkAsUpdated(_currentUser.UserId, _clock.UtcNow);

        await _repository.UpdateAsync(niveau, cancellationToken);

        await _auditService.EnregistrerAsync("Niveau.Desactiver", "Niveau", id.ToString(),
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ReactiverAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var niveau = await _repository.GetByIdAsync(id, cancellationToken);
        if (niveau is null)
            return Result.Failure(Error.NotFound("Niveau introuvable."));

        niveau.Reactiver();
        niveau.MarkAsUpdated(_currentUser.UserId, _clock.UtcNow);

        await _repository.UpdateAsync(niveau, cancellationToken);

        await _auditService.EnregistrerAsync("Niveau.Reactiver", "Niveau", id.ToString(),
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    public Task<Niveau?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _repository.GetByIdAsync(id, cancellationToken);

    public Task<IReadOnlyList<Niveau>> GetAllAsync(bool actifsUniquement = true, CancellationToken cancellationToken = default)
        => _repository.GetAllAsync(actifsUniquement, cancellationToken);
}
