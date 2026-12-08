using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Common.Repositories;

public interface IPaiementRepository
{
    Task<Paiement?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Paiement>> GetByInscriptionAsync(Guid inscriptionId, CancellationToken cancellationToken = default);

    /// <summary>Charge aussi l'inscription, l'étudiant et l'année pour l'affichage.</summary>
    Task<IReadOnlyList<Paiement>> GetRecentsAsync(int nombreMaximum, CancellationToken cancellationToken = default);

    /// <summary>Somme des paiements valides de chaque inscription d'une année (clé = inscription).</summary>
    Task<IReadOnlyDictionary<Guid, int>> GetTotauxValidesParInscriptionAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default);

    Task AddAsync(Paiement paiement, CancellationToken cancellationToken = default);
    Task UpdateAsync(Paiement paiement, CancellationToken cancellationToken = default);
}
