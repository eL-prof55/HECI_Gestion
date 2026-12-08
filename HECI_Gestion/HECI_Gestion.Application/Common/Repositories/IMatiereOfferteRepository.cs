using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Common.Repositories;

public interface IMatiereOfferteRepository
{
    Task<IReadOnlyList<MatiereOfferte>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Matières offertes d'une classe (année + filière + niveau), avec la matière chargée.</summary>
    Task<IReadOnlyList<MatiereOfferte>> GetByClasseAsync(Guid anneeScolaireId, Guid filiereId, Guid niveauId, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid anneeScolaireId, Guid filiereId, Guid niveauId, Guid matiereId, CancellationToken cancellationToken = default);
    Task AddAsync(MatiereOfferte matiereOfferte, CancellationToken cancellationToken = default);
}
