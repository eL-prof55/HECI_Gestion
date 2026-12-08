using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Common.Repositories;

public interface INoteRepository
{
    Task<Note?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Note?> GetAsync(Guid inscriptionId, Guid matiereOfferteId, Guid semestreId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Note>> GetByInscriptionAndSemestreAsync(Guid inscriptionId, Guid semestreId, CancellationToken cancellationToken = default);
    Task AddAsync(Note note, CancellationToken cancellationToken = default);
    Task UpdateAsync(Note note, CancellationToken cancellationToken = default);

    /// <summary>Ajoute et modifie un lot de notes dans une seule transaction.</summary>
    Task EnregistrerLotAsync(IReadOnlyCollection<Note> notesAAjouter, IReadOnlyCollection<Note> notesAModifier, CancellationToken cancellationToken = default);
}
