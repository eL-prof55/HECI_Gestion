using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Application.Inscriptions;

public interface IInscriptionService
{
    Task<Result<Inscription>> InscrireNouveauAsync(
        Guid etudiantId, Guid anneeScolaireId, Guid filiereId, Guid niveauId,
        DateTime dateInscription, CancellationToken cancellationToken = default);

    Task<Result<Inscription>> ReinscrireAsync(
        Guid etudiantId, Guid anneeScolaireId, Guid filiereId, Guid niveauId,
        Guid inscriptionPrecedenteId, DateTime dateInscription,
        CancellationToken cancellationToken = default);

    /// <summary>Autorisé à l'Administrateur et à la Secrétaire ; refusé si l'année est verrouillée. Le motif est tracé dans l'historique.</summary>
    Task<Result> ChangerStatutAsync(Guid id, StatutInscription nouveauStatut, string? motif = null, CancellationToken cancellationToken = default);

    Task<Inscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Inscription>> GetByEtudiantAsync(Guid etudiantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Inscription>> GetRecentesAsync(int nombreMaximum = 500, CancellationToken cancellationToken = default);
}
