using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Common.Repositories;

public interface IPantheonRepository
{
    Task<IReadOnlyList<Pantheon>> GetAllAsync(CancellationToken cancellationToken = default);
}
