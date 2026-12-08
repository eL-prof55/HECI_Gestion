using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.AnneesScolaires;

public interface IAnneeScolaireService
{
    /// <summary>Crée l'année et ses deux semestres (S1 et S2).</summary>
    Task<Result<AnneeScolaire>> CreerAsync(string libelle, DateTime dateDebut, DateTime dateFin, CancellationToken cancellationToken = default);

    /// <summary>Règle existante conservée : l'année active précédente est clôturée.</summary>
    Task<Result> ActiverAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result> CloturerAsync(Guid id, CancellationToken cancellationToken = default);
    /// <summary>Déverrouillage exceptionnel, réservé à l'Administrateur, avec motif tracé (cahier des charges §6).</summary>
    Task<Result> DeverrouillerAsync(Guid id, string motif, CancellationToken cancellationToken = default);
    Task<AnneeScolaire?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AnneeScolaire?> GetAnneeActiveAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AnneeScolaire>> GetAllAsync(CancellationToken cancellationToken = default);
}
