namespace HECI_Gestion.Application.Notes;

public interface IReleveService
{
    Task<byte[]> GenererReleveAsync(Guid inscriptionId, Guid semestreId, CancellationToken cancellationToken = default);
}
