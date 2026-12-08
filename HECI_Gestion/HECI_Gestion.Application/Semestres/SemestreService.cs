using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Semestres;

public sealed class SemestreService : ISemestreService
{
    private readonly ISemestreRepository _repository;

    public SemestreService(ISemestreRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Semestre>> GetByAnneeAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default)
        => _repository.GetByAnneeAsync(anneeScolaireId, cancellationToken);
}
