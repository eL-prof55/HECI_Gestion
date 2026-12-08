using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Semestres;

public interface ISemestreService
{
    Task<IReadOnlyList<Semestre>> GetByAnneeAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default);
}
