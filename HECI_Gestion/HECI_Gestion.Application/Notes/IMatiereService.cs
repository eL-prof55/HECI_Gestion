using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Notes;

public interface IMatiereService
{
    Task<Result<Matiere>> CreerAsync(string code, string libelle, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Matiere>> GetAllAsync(bool actifsUniquement = true, CancellationToken cancellationToken = default);
}
