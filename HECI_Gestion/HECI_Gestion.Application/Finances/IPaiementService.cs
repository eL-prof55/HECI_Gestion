using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Finances;

public interface IPaiementService
{
    Task<Result<Paiement>> EnregistrerAsync(
        Guid inscriptionId,
        int montant,
        DateTime datePaiement,
        string? reference = null,
        string? commentaire = null,
        CancellationToken cancellationToken = default);

    Task<Result> AnnulerAsync(Guid paiementId, string motif, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Paiement>> GetByInscriptionAsync(Guid inscriptionId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Paiement>> GetRecentsAsync(int nombreMaximum = 500, CancellationToken cancellationToken = default);

    Task<int> GetTotalPayeAsync(Guid inscriptionId, CancellationToken cancellationToken = default);
}
