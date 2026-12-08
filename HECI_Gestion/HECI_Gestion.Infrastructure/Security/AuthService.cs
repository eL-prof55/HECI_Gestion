using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Application.Security;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace HECI_Gestion.Infrastructure.Security;

public sealed class AuthService : IAuthService
{
    public const int NombreMaximumEchecs = 3; // cahier des charges §4
    public static readonly TimeSpan DureeVerrouillage = TimeSpan.FromMinutes(5);

    private const string MessageIdentifiantsIncorrects = "Identifiants incorrects.";

    private readonly IUtilisateurRepository _utilisateurRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IClock _clock;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUtilisateurRepository utilisateurRepository,
        IPasswordHasher passwordHasher,
        IClock clock,
        ILogger<AuthService> logger)
    {
        _utilisateurRepository = utilisateurRepository;
        _passwordHasher = passwordHasher;
        _clock = clock;
        _logger = logger;
    }

    public async Task<Result<Utilisateur>> AuthentifierAsync(string nomUtilisateur, string motDePasse, CancellationToken cancellationToken = default)
    {
        var utilisateur = await _utilisateurRepository.GetByNomUtilisateurAsync(nomUtilisateur ?? string.Empty, cancellationToken);

        if (utilisateur is null || !utilisateur.EstActif)
        {
            _logger.LogWarning("Échec de connexion : compte inconnu ou désactivé ({NomUtilisateur}).", nomUtilisateur);
            return Result.Failure<Utilisateur>(Error.Unauthorized(MessageIdentifiantsIncorrects));
        }

        var maintenant = _clock.UtcNow;

        if (utilisateur.EstVerrouilleA(maintenant))
        {
            _logger.LogWarning("Connexion refusée : compte verrouillé ({NomUtilisateur}).", utilisateur.NomUtilisateur);
            return Result.Failure<Utilisateur>(Error.Unauthorized(
                "Trop de tentatives. Réessayez dans quelques minutes."));
        }

        var verification = _passwordHasher.Verifier(utilisateur.MotDePasseHash, motDePasse ?? string.Empty);

        if (verification == ResultatVerificationMotDePasse.Echec)
        {
            utilisateur.EnregistrerEchecConnexion(maintenant, NombreMaximumEchecs, DureeVerrouillage);
            await _utilisateurRepository.UpdateAsync(utilisateur, cancellationToken);

            _logger.LogWarning("Échec de connexion : mot de passe incorrect ({NomUtilisateur}).", utilisateur.NomUtilisateur);
            return Result.Failure<Utilisateur>(Error.Unauthorized(MessageIdentifiantsIncorrects));
        }

        if (verification == ResultatVerificationMotDePasse.SuccesAvecAncienFormat)
            utilisateur.RemplacerHashSansChangerMotDePasse(_passwordHasher.Hacher(motDePasse!));

        utilisateur.EnregistrerConnexionReussie(maintenant);
        await _utilisateurRepository.UpdateAsync(utilisateur, cancellationToken);

        _logger.LogInformation("Connexion réussie ({NomUtilisateur}).", utilisateur.NomUtilisateur);
        return Result.Success(utilisateur);
    }
}
