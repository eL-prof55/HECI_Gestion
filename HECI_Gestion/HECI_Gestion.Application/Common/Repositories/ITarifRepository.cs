using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Common.Repositories;

public interface ITarifRepository
{
    Task<TarifScolarite?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TarifScolarite>> GetByAnneeAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TarifScolarite>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Priorité : tarif de la filière, puis du Panthéon, puis tarif général du niveau.</summary>
    Task<TarifScolarite?> GetTarifAsync(Guid anneeScolaireId, Guid niveauId, Guid? filiereId = null, Guid? pantheonId = null, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid anneeScolaireId, Guid niveauId, Guid? filiereId, Guid? pantheonId, CancellationToken cancellationToken = default);
    Task AddAsync(TarifScolarite tarif, CancellationToken cancellationToken = default);
    Task UpdateAsync(TarifScolarite tarif, CancellationToken cancellationToken = default);
}
