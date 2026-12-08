using HECI_Gestion.Application.Common;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Etudiants;

public interface IEtudiantService
{
    Task<Result<Etudiant>> CreerAsync(
        string matricule, string nom, string prenoms, string sexe,
        DateTime? dateNaissance = null, string? lieuNaissance = null,
        string? nationalite = null, string? telephone1 = null,
        string? email = null, string? adresse = null, string? ville = null,
        string? telephone2 = null,
        CancellationToken cancellationToken = default);

    /// <summary>Autorisé à l'Administrateur et à la Secrétaire. Le matricule ne change jamais.</summary>
    Task<Result> ModifierAsync(Guid id,
        string nom, string prenoms, string sexe,
        DateTime? dateNaissance, string? lieuNaissance, string? nationalite,
        string? telephone1, string? telephone2, string? email,
        string? adresse, string? ville,
        CancellationToken cancellationToken = default);

    Task<Etudiant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Etudiant?> GetByMatriculeAsync(string matricule, CancellationToken cancellationToken = default);

    /// <summary>Recherche insensible à la casse et aux accents (matricule, nom, prénoms, téléphone).</summary>
    Task<IReadOnlyList<Etudiant>> SearchAsync(string? terme, int skip = 0, int take = 50, CancellationToken cancellationToken = default);
    Task<PageDeResultats<Etudiant>> RechercherParPageAsync(string? terme, int numeroPage, int tailleDePage, CancellationToken cancellationToken = default);
}
