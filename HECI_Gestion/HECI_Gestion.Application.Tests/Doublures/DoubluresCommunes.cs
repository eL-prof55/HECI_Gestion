using HECI_Gestion.Application.Common;
using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Application.Tests.Doublures;

public sealed class HorlogeFixe : IClock
{
    public DateTime UtcNow { get; set; } = new(2026, 12, 4, 9, 0, 0, DateTimeKind.Utc);
}

public sealed class UtilisateurConnecteDeTest : ICurrentUser
{
    public Guid? UserId { get; set; } = Guid.NewGuid();
    public string? UserName { get; set; } = "Testeur";
    public RoleUtilisateur? Role { get; set; } = RoleUtilisateur.Secretaire;
    public bool IsAuthenticated => UserId.HasValue;
    public bool EstAdministrateur => IsAuthenticated && Role == RoleUtilisateur.Admin;

    public static UtilisateurConnecteDeTest Administrateur() => new() { Role = RoleUtilisateur.Admin };
    public static UtilisateurConnecteDeTest Secretaire() => new() { Role = RoleUtilisateur.Secretaire };
}

public sealed class AuditEnMemoire : IAuditService
{
    public List<string> ActionsEnregistrees { get; } = new();

    public Task EnregistrerAsync(string action, string entite, string? entiteId = null, object? anciennesValeurs = null,
        object? nouvellesValeurs = null, string? motif = null, CancellationToken cancellationToken = default)
    {
        ActionsEnregistrees.Add(action);
        return Task.CompletedTask;
    }
}
