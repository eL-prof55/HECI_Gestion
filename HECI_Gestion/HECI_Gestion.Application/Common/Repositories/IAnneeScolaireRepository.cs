using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Common.Repositories;

public interface IAnneeScolaireRepository
{
    Task<AnneeScolaire?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AnneeScolaire?> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AnneeScolaire>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsByLibelleAsync(string libelle, CancellationToken cancellationToken = default);
    Task AjouterAvecSemestresAsync(AnneeScolaire annee, IReadOnlyList<Semestre> semestres, CancellationToken cancellationToken = default);
    Task UpdateAsync(AnneeScolaire annee, CancellationToken cancellationToken = default);

    /// <summary>Clôture l'ancienne année active puis active la nouvelle, dans une seule transaction.</summary>
    Task RemplacerAnneeActiveAsync(AnneeScolaire? ancienneAnneeActive, AnneeScolaire nouvelleAnneeActive, CancellationToken cancellationToken = default);
}
