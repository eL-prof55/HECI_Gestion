using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.TableauDeBord;

public sealed record ResumeTableauDeBord(
    int NombreEtudiants,
    int NombreInscriptionsActives,
    long TotalPaiementsDuMois,
    string? LibelleAnneeActive,
    IReadOnlyList<Inscription> DernieresInscriptions);

public interface ITableauDeBordService
{
    Task<ResumeTableauDeBord> GetResumeAsync(CancellationToken cancellationToken = default);
}
