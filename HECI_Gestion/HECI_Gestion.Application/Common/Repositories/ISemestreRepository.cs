using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Common.Repositories;

public interface ISemestreRepository
{
    Task<Semestre?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Semestre>> GetByAnneeAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default);
}
