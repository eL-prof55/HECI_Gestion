using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Security;

public interface IAuthService
{
    /// <summary>
    /// Vérifie les identifiants. Après 3 échecs, le compte est verrouillé 5 minutes.
    /// </summary>
    Task<Result<Utilisateur>> AuthentifierAsync(string nomUtilisateur, string motDePasse, CancellationToken cancellationToken = default);
}
