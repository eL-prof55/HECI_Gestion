using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Application.Utilisateurs;

public sealed class UtilisateurService : IUtilisateurService
{
    private readonly IUtilisateurRepository _repository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAuditService _auditService;
    private readonly IClock _clock;
    private readonly ICurrentUser _currentUser;

    public UtilisateurService(
        IUtilisateurRepository repository,
        IPasswordHasher passwordHasher,
        IAuditService auditService,
        IClock clock,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _auditService = auditService;
        _clock = clock;
        _currentUser = currentUser;
    }

    public async Task<Result<Utilisateur>> CreerAsync(
        string nomUtilisateur, string nomComplet, string motDePasse, RoleUtilisateur role,
        CancellationToken cancellationToken = default)
    {
        if (!_currentUser.EstAdministrateur)
            return Result.Failure<Utilisateur>(Error.Forbidden(MessagesErreur.ActionReserveeAdministrateur));

        var erreurMotDePasse = ReglesMotDePasse.TrouverErreur(motDePasse);
        if (erreurMotDePasse is not null)
            return Result.Failure<Utilisateur>(Error.Validation(erreurMotDePasse));

        if (await _repository.ExistsNomUtilisateurAsync(nomUtilisateur ?? string.Empty, cancellationToken))
            return Result.Failure<Utilisateur>(Error.Conflict("Ce nom d'utilisateur existe déjà."));

        Utilisateur utilisateur;
        try
        {
            utilisateur = Utilisateur.Creer(nomUtilisateur!, _passwordHasher.Hacher(motDePasse), nomComplet, role,
                doitChangerMotDePasse: true);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure<Utilisateur>(ErreursDomaine.VersErreur(exception));
        }

        utilisateur.MarkAsCreated(_currentUser.UserId, _clock.UtcNow);

        await _repository.AddAsync(utilisateur, cancellationToken);

        await _auditService.EnregistrerAsync("Utilisateur.Creer", "Utilisateur", utilisateur.Id.ToString(),
            nouvellesValeurs: new { utilisateur.NomUtilisateur, utilisateur.NomComplet, Role = utilisateur.Role.ToString() },
            cancellationToken: cancellationToken);

        return Result.Success(utilisateur);
    }

    public async Task<Result<IReadOnlyList<Utilisateur>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        if (!_currentUser.EstAdministrateur)
            return Result.Failure<IReadOnlyList<Utilisateur>>(Error.Forbidden(MessagesErreur.ActionReserveeAdministrateur));

        var utilisateurs = await _repository.GetAllAsync(cancellationToken);
        return Result.Success(utilisateurs);
    }

    public async Task<Result> ChangerMonMotDePasseAsync(string motDePasseActuel, string nouveauMotDePasse, CancellationToken cancellationToken = default)
    {
        if (_currentUser.UserId is null)
            return Result.Failure(Error.Unauthorized("Aucun utilisateur connecté."));

        var utilisateur = await _repository.GetByIdAsync(_currentUser.UserId.Value, cancellationToken);
        if (utilisateur is null)
            return Result.Failure(Error.NotFound("Utilisateur introuvable."));

        if (_passwordHasher.Verifier(utilisateur.MotDePasseHash, motDePasseActuel ?? string.Empty) == ResultatVerificationMotDePasse.Echec)
            return Result.Failure(Error.Validation("Le mot de passe actuel est incorrect."));

        var erreurMotDePasse = ReglesMotDePasse.TrouverErreur(nouveauMotDePasse);
        if (erreurMotDePasse is not null)
            return Result.Failure(Error.Validation(erreurMotDePasse));

        if (nouveauMotDePasse == motDePasseActuel)
            return Result.Failure(Error.Validation("Le nouveau mot de passe doit être différent de l'actuel."));

        utilisateur.ChangerMotDePasse(_passwordHasher.Hacher(nouveauMotDePasse));
        utilisateur.MarkAsUpdated(_currentUser.UserId, _clock.UtcNow);

        await _repository.UpdateAsync(utilisateur, cancellationToken);

        await _auditService.EnregistrerAsync("Utilisateur.ChangerMotDePasse", "Utilisateur", utilisateur.Id.ToString(),
            cancellationToken: cancellationToken);

        return Result.Success();
    }
}
