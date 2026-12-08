using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Common.Repositories;

public interface IInscriptionRepository
{
    /// <summary>Charge l'inscription avec son étudiant, son année, sa filière et son niveau (lecture seule).</summary>
    Task<Inscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Les inscriptions annulées sont ignorées : elles n'empêchent pas une nouvelle inscription.</summary>
    Task<Inscription?> GetNonAnnuleeByEtudiantAndAnneeAsync(Guid etudiantId, Guid anneeScolaireId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Inscription>> GetByEtudiantAsync(Guid etudiantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Inscription>> GetByAnneeAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Inscription>> GetRecentesAsync(int nombreMaximum, CancellationToken cancellationToken = default);
    Task AddAsync(Inscription inscription, CancellationToken cancellationToken = default);
    Task UpdateAsync(Inscription inscription, CancellationToken cancellationToken = default);
}
