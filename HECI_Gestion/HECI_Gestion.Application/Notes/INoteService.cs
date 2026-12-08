using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Notes;

public interface INoteService
{
    Task<Result<Note>> SaisirOuModifierAsync(
        Guid inscriptionId, Guid matiereOfferteId, Guid semestreId,
        int? noteSur20Centiemes, bool estAbsent = false, string? appreciation = null,
        CancellationToken cancellationToken = default);

    /// <summary>Toutes les matières de la classe de l'inscription, même celles sans note.</summary>
    Task<Result<FeuilleDeNotes>> GetFeuilleDeNotesAsync(Guid inscriptionId, Guid semestreId, CancellationToken cancellationToken = default);

    /// <summary>Enregistre uniquement les lignes modifiées, en une seule transaction.</summary>
    Task<Result<int>> EnregistrerFeuilleDeNotesAsync(Guid inscriptionId, Guid semestreId, IReadOnlyList<SaisieNote> saisies, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Note>> GetByInscriptionAndSemestreAsync(Guid inscriptionId, Guid semestreId, CancellationToken cancellationToken = default);

    Task<decimal?> CalculerMoyenneAsync(Guid inscriptionId, Guid semestreId, CancellationToken cancellationToken = default);
}
