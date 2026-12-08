using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Etudiants;

public sealed class EtudiantService : IEtudiantService
{
    private readonly IEtudiantRepository _repository;
    private readonly IAuditService _auditService;
    private readonly IClock _clock;
    private readonly ICurrentUser _currentUser;

    public EtudiantService(
        IEtudiantRepository repository,
        IAuditService auditService,
        IClock clock,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _auditService = auditService;
        _clock = clock;
        _currentUser = currentUser;
    }

    public async Task<Result<Etudiant>> CreerAsync(
        string matricule, string nom, string prenoms, string sexe,
        DateTime? dateNaissance = null, string? lieuNaissance = null,
        string? nationalite = null, string? telephone1 = null,
        string? email = null, string? adresse = null, string? ville = null,
        string? telephone2 = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(matricule))
            return Result.Failure<Etudiant>(Error.Validation("Le matricule est obligatoire."));

        if (await _repository.ExistsMatriculeAsync(matricule, cancellationToken))
            return Result.Failure<Etudiant>(Error.Conflict("Ce matricule existe déjà."));

        Etudiant etudiant;
        try
        {
            etudiant = Etudiant.Creer(matricule, nom, prenoms, sexe,
                dateNaissance, lieuNaissance, nationalite, telephone1, email, adresse, ville, telephone2);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure<Etudiant>(ErreursDomaine.VersErreur(exception));
        }

        etudiant.MarkAsCreated(_currentUser.UserId, _clock.UtcNow);

        await _repository.AddAsync(etudiant, cancellationToken);

        await _auditService.EnregistrerAsync(
            "Etudiant.Creer", "Etudiant", etudiant.Id.ToString(),
            nouvellesValeurs: new { etudiant.Matricule, etudiant.Nom, etudiant.Prenoms },
            cancellationToken: cancellationToken);

        return Result.Success(etudiant);
    }

    public async Task<Result> ModifierAsync(Guid id,
        string nom, string prenoms, string sexe,
        DateTime? dateNaissance, string? lieuNaissance, string? nationalite,
        string? telephone1, string? telephone2, string? email,
        string? adresse, string? ville,
        CancellationToken cancellationToken = default)
    {
        var etudiant = await _repository.GetByIdAsync(id, cancellationToken);
        if (etudiant is null)
            return Result.Failure(Error.NotFound("Étudiant introuvable."));

        var anciennesValeurs = InstantaneEtudiant(etudiant);

        try
        {
            etudiant.ModifierInformationsPersonnelles(nom, prenoms, sexe, dateNaissance,
                lieuNaissance, nationalite, telephone1, telephone2, email, adresse, ville);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure(ErreursDomaine.VersErreur(exception));
        }

        etudiant.MarkAsUpdated(_currentUser.UserId, _clock.UtcNow);

        await _repository.UpdateAsync(etudiant, cancellationToken);

        // Historique des modifications (cahier des charges §10.1 D) : valeurs avant et après
        await _auditService.EnregistrerAsync("Etudiant.Modifier", "Etudiant", id.ToString(),
            anciennesValeurs: anciennesValeurs,
            nouvellesValeurs: InstantaneEtudiant(etudiant),
            cancellationToken: cancellationToken);

        return Result.Success();
    }

    private static object InstantaneEtudiant(Etudiant etudiant) => new
    {
        etudiant.Nom,
        etudiant.Prenoms,
        etudiant.Sexe,
        etudiant.DateNaissance,
        etudiant.LieuNaissance,
        etudiant.Nationalite,
        etudiant.Telephone1,
        etudiant.Telephone2,
        etudiant.Email,
        etudiant.Adresse,
        etudiant.Ville
    };

    public Task<Etudiant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _repository.GetByIdAsync(id, cancellationToken);

    public Task<Etudiant?> GetByMatriculeAsync(string matricule, CancellationToken cancellationToken = default)
        => _repository.GetByMatriculeAsync(matricule, cancellationToken);

    public Task<IReadOnlyList<Etudiant>> SearchAsync(string? terme, int skip = 0, int take = 50, CancellationToken cancellationToken = default)
    {
        var termeNormalise = TexteRecherche.Normaliser(terme);
        return _repository.SearchAsync(termeNormalise.Length == 0 ? null : termeNormalise, skip, take, cancellationToken);
    }

    public async Task<PageDeResultats<Etudiant>> RechercherParPageAsync(string? terme, int numeroPage, int tailleDePage, CancellationToken cancellationToken = default)
    {
        Pagination.VerifierTailleDePage(tailleDePage);
        var termeNormalise = TexteRecherche.Normaliser(terme);
        var termeRecherche = termeNormalise.Length == 0 ? null : termeNormalise;

        var nombreTotal = await _repository.CompterAsync(termeRecherche, cancellationToken);
        var numeroPageValide = Pagination.NumeroPageValide(numeroPage, nombreTotal, tailleDePage);
        var etudiants = await _repository.SearchAsync(termeRecherche, (numeroPageValide - 1) * tailleDePage, tailleDePage, cancellationToken);

        return new PageDeResultats<Etudiant>(etudiants, numeroPageValide, tailleDePage, nombreTotal);
    }
}
