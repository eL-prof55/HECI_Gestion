using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Finances;

public sealed class TarifService : ITarifService
{
    private readonly ITarifRepository _repository;
    private readonly IAuditService _auditService;
    private readonly IClock _clock;
    private readonly ICurrentUser _currentUser;

    public TarifService(ITarifRepository repository, IAuditService auditService, IClock clock, ICurrentUser currentUser)
    {
        _repository = repository;
        _auditService = auditService;
        _clock = clock;
        _currentUser = currentUser;
    }

    public async Task<Result<TarifScolarite>> CreerAsync(
        Guid anneeScolaireId, Guid niveauId, int montant,
        Guid? pantheonId = null, Guid? filiereId = null,
        CancellationToken cancellationToken = default)
    {
        if (await _repository.ExistsAsync(anneeScolaireId, niveauId, filiereId, pantheonId, cancellationToken))
            return Result.Failure<TarifScolarite>(Error.Conflict("Un tarif existe déjà pour cette année, ce niveau et cette filière ou ce Panthéon."));

        TarifScolarite tarif;
        try
        {
            tarif = TarifScolarite.Creer(anneeScolaireId, niveauId, montant, pantheonId, filiereId);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure<TarifScolarite>(ErreursDomaine.VersErreur(exception));
        }

        tarif.MarkAsCreated(_currentUser.UserId, _clock.UtcNow);

        await _repository.AddAsync(tarif, cancellationToken);

        await _auditService.EnregistrerAsync("Tarif.Creer", "TarifScolarite", tarif.Id.ToString(),
            nouvellesValeurs: new { montant, anneeScolaireId, niveauId, pantheonId, filiereId },
            cancellationToken: cancellationToken);

        return Result.Success(tarif);
    }

    public Task<IReadOnlyList<TarifScolarite>> GetByAnneeAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default)
        => _repository.GetByAnneeAsync(anneeScolaireId, cancellationToken);

    public Task<IReadOnlyList<TarifScolarite>> GetAllAsync(CancellationToken cancellationToken = default)
        => _repository.GetAllAsync(cancellationToken);

    public async Task<int?> GetMontantAsync(Guid anneeScolaireId, Guid niveauId, Guid? filiereId = null, Guid? pantheonId = null, CancellationToken cancellationToken = default)
    {
        var tarif = await _repository.GetTarifAsync(anneeScolaireId, niveauId, filiereId, pantheonId, cancellationToken);
        return tarif?.Montant;
    }
}
