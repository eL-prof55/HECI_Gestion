using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.MatieresOffertes;

public interface IMatiereOfferteService
{
    Task<Result<MatiereOfferte>> CreerAsync(
        Guid anneeScolaireId, Guid filiereId, Guid niveauId, Guid matiereId,
        int coefficientEnCentiemes, int volumeHoraire = 0,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MatiereOfferte>> GetAllAsync(CancellationToken cancellationToken = default);
}
