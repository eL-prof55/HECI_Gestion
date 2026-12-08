using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Notes;

public sealed class MatiereService : IMatiereService
{
    private readonly IMatiereRepository _repository;
    private readonly IAuditService _auditService;
    private readonly IClock _clock;
    private readonly ICurrentUser _currentUser;

    public MatiereService(IMatiereRepository repository, IAuditService auditService, IClock clock, ICurrentUser currentUser)
    {
        _repository = repository;
        _auditService = auditService;
        _clock = clock;
        _currentUser = currentUser;
    }

    public async Task<Result<Matiere>> CreerAsync(string code, string libelle, CancellationToken cancellationToken = default)
    {
        Matiere matiere;
        try
        {
            matiere = Matiere.Creer(code, libelle);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure<Matiere>(ErreursDomaine.VersErreur(exception));
        }

        if (await _repository.ExistsCodeAsync(matiere.Code, cancellationToken))
            return Result.Failure<Matiere>(Error.Conflict("Une matière avec ce code existe déjà."));

        matiere.MarkAsCreated(_currentUser.UserId, _clock.UtcNow);

        await _repository.AddAsync(matiere, cancellationToken);

        await _auditService.EnregistrerAsync("Matiere.Creer", "Matiere", matiere.Id.ToString(),
            nouvellesValeurs: new { matiere.Code, matiere.Libelle },
            cancellationToken: cancellationToken);

        return Result.Success(matiere);
    }

    public Task<IReadOnlyList<Matiere>> GetAllAsync(bool actifsUniquement = true, CancellationToken cancellationToken = default)
        => _repository.GetAllAsync(actifsUniquement, cancellationToken);
}
