using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Common.Repositories;

public interface IUtilisateurRepository
{
    Task<Utilisateur?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Utilisateur?> GetByNomUtilisateurAsync(string nomUtilisateur, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Utilisateur>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsNomUtilisateurAsync(string nomUtilisateur, CancellationToken cancellationToken = default);
    Task AddAsync(Utilisateur utilisateur, CancellationToken cancellationToken = default);
    Task UpdateAsync(Utilisateur utilisateur, CancellationToken cancellationToken = default);
}
