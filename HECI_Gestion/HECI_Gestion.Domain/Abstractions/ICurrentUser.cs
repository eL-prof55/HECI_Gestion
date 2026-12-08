using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Domain.Abstractions;

public interface ICurrentUser
{
    Guid? UserId { get; }
    string? UserName { get; }
    RoleUtilisateur? Role { get; }
    bool IsAuthenticated { get; }
    bool EstAdministrateur { get; }
}
