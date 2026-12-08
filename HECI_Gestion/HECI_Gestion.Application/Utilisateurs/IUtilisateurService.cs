using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Application.Utilisateurs;

public interface IUtilisateurService
{
    Task<Result<Utilisateur>> CreerAsync(string nomUtilisateur, string nomComplet, string motDePasse, RoleUtilisateur role, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Utilisateur>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result> ChangerMonMotDePasseAsync(string motDePasseActuel, string nouveauMotDePasse, CancellationToken cancellationToken = default);
}
