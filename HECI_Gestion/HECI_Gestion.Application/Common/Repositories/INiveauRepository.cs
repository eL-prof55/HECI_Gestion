using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Common.Repositories;

public interface INiveauRepository
{
    Task<Niveau?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Niveau>> GetAllAsync(bool actifsUniquement = true, CancellationToken cancellationToken = default);
    Task<bool> ExistsByOrdreAsync(int ordre, CancellationToken cancellationToken = default);
    Task AddAsync(Niveau niveau, CancellationToken cancellationToken = default);
    Task UpdateAsync(Niveau niveau, CancellationToken cancellationToken = default);
}
