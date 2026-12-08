using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Common.Repositories;

public interface IMatiereRepository
{
    Task<Matiere?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Matiere>> GetAllAsync(bool actifsUniquement = true, CancellationToken cancellationToken = default);
    Task<bool> ExistsCodeAsync(string code, CancellationToken cancellationToken = default);
    Task AddAsync(Matiere matiere, CancellationToken cancellationToken = default);
    Task UpdateAsync(Matiere matiere, CancellationToken cancellationToken = default);
}
