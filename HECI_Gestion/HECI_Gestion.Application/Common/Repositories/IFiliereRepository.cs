using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Common.Repositories;

public interface IFiliereRepository
{
    Task<Filiere?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Filiere>> GetAllAsync(bool actifsUniquement = true, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Filiere>> GetByPantheonAsync(Guid pantheonId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid pantheonId, string code, Guid? filiereIdAExclure = null, CancellationToken cancellationToken = default);
    Task AddAsync(Filiere filiere, CancellationToken cancellationToken = default);
    Task UpdateAsync(Filiere filiere, CancellationToken cancellationToken = default);
}
