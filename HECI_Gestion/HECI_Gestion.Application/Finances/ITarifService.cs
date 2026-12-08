using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Finances;

public interface ITarifService
{
    Task<Result<TarifScolarite>> CreerAsync(Guid anneeScolaireId, Guid niveauId, int montant, Guid? pantheonId = null, Guid? filiereId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TarifScolarite>> GetByAnneeAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TarifScolarite>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Renvoie null quand aucun tarif n'est défini (au lieu de 0, qui faussait le solde).</summary>
    Task<int?> GetMontantAsync(Guid anneeScolaireId, Guid niveauId, Guid? filiereId = null, Guid? pantheonId = null, CancellationToken cancellationToken = default);
}
