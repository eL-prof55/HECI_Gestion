using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Infrastructure.Security;

/// <summary>
/// Utilisateur connecté sur ce poste. Une seule instance pour toute l'application :
/// elle est enregistrée une fois et exposée aussi sous l'interface ICurrentUser.
/// </summary>
public sealed class CurrentUserService : ICurrentUser
{
    public Guid? UserId { get; private set; }
    public string? UserName { get; private set; }
    public RoleUtilisateur? Role { get; private set; }
    public bool IsAuthenticated => UserId.HasValue;
    public bool EstAdministrateur => IsAuthenticated && Role == RoleUtilisateur.Admin;

    public void SetUser(Guid userId, string username, RoleUtilisateur role)
    {
        UserId = userId;
        UserName = username;
        Role = role;
    }

    public void Clear()
    {
        UserId = null;
        UserName = null;
        Role = null;
    }
}
