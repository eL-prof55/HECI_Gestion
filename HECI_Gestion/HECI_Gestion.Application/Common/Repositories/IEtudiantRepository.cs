using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Common.Repositories;

public interface IEtudiantRepository
{
    Task<Etudiant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Etudiant?> GetByMatriculeAsync(string matricule, CancellationToken cancellationToken = default);

    /// <summary>Le terme doit déjà être normalisé avec TexteRecherche.Normaliser.</summary>
    Task<IReadOnlyList<Etudiant>> SearchAsync(string? termeNormalise, int skip = 0, int take = 50, CancellationToken cancellationToken = default);
    Task<int> CompterAsync(string? termeNormalise, CancellationToken cancellationToken = default);

    Task<bool> ExistsMatriculeAsync(string matricule, CancellationToken cancellationToken = default);
    Task AddAsync(Etudiant etudiant, CancellationToken cancellationToken = default);
    Task UpdateAsync(Etudiant etudiant, CancellationToken cancellationToken = default);
}
