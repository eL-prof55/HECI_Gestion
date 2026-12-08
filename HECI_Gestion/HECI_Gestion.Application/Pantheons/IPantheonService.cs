using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Pantheons;

public interface IPantheonService
{
    Task<IReadOnlyList<Pantheon>> GetAllAsync(CancellationToken cancellationToken = default);
}
