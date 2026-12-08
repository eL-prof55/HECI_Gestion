using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Pantheons;

public sealed class PantheonService : IPantheonService
{
    private readonly IPantheonRepository _repository;

    public PantheonService(IPantheonRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Pantheon>> GetAllAsync(CancellationToken cancellationToken = default)
        => _repository.GetAllAsync(cancellationToken);
}
