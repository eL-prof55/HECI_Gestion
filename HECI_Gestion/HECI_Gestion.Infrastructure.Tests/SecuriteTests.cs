using System.Security.Cryptography;
using System.Text;
using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Application.Security;
using HECI_Gestion.Application.Utilisateurs;
using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;
using HECI_Gestion.Infrastructure.Persistence;
using HECI_Gestion.Infrastructure.Security;

namespace HECI_Gestion.Infrastructure.Tests;

public class SecuriteTests
{
    [Fact]
    public void PasswordHasher_SelAleatoire_EtVerification()
    {
        var hasher = new PasswordHasher();

        var premierHash = hasher.Hacher("MotDePasse2026");
        var secondHash = hasher.Hacher("MotDePasse2026");

        Assert.NotEqual(premierHash, secondHash);
        Assert.StartsWith("PBKDF2-SHA256$", premierHash);
        Assert.Equal(ResultatVerificationMotDePasse.Succes, hasher.Verifier(premierHash, "MotDePasse2026"));
        Assert.Equal(ResultatVerificationMotDePasse.Echec, hasher.Verifier(premierHash, "mauvais"));
    }

    [Fact]
    public void PasswordHasher_ReconnaitLAncienFormatSha256()
    {
        var ancienHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("admin123")));

        Assert.Equal(ResultatVerificationMotDePasse.SuccesAvecAncienFormat, new PasswordHasher().Verifier(ancienHash, "admin123"));
        Assert.Equal(ResultatVerificationMotDePasse.Echec, new PasswordHasher().Verifier(ancienHash, "admin124"));
    }

    [Fact]
    public async Task UnSeulUtilisateurConnecte_PourToutesLesInterfaces()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();

        baseDeTest.Obtenir<CurrentUserService>().SetUser(Guid.NewGuid(), "Admin", RoleUtilisateur.Admin);

        Assert.Same(baseDeTest.Obtenir<CurrentUserService>(), baseDeTest.Obtenir<ICurrentUser>());
        Assert.True(baseDeTest.Obtenir<ICurrentUser>().EstAdministrateur);
    }

    [Fact]
    public async Task AdministrateurInitial_DoitChangerSonMotDePasse()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();

        var resultat = await baseDeTest.Obtenir<IAuthService>()
            .AuthentifierAsync(DataSeeder.NomUtilisateurAdministrateurParDefaut, DataSeeder.MotDePasseAdministrateurParDefaut);

        Assert.True(resultat.IsSuccess);
        Assert.True(resultat.Value.DoitChangerMotDePasse);
        Assert.Equal(RoleUtilisateur.Admin, resultat.Value.Role);
    }

    [Fact]
    public async Task Connexion_VerrouilleeApresCinqEchecs()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        var authService = baseDeTest.Obtenir<IAuthService>();

        for (var tentative = 0; tentative < AuthService.NombreMaximumEchecs; tentative++)
            await authService.AuthentifierAsync("admin", "mauvais-mot-de-passe");

        var avecLeBonMotDePasse = await authService.AuthentifierAsync("admin", DataSeeder.MotDePasseAdministrateurParDefaut);

        Assert.True(avecLeBonMotDePasse.IsFailure);
    }

    [Fact]
    public async Task AncienHashSha256_EstRemplaceALaConnexion()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        var depot = baseDeTest.Obtenir<IUtilisateurRepository>();
        var ancienHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("Ancien2025")));
        var ancienUtilisateur = Utilisateur.Creer("ancien", ancienHash, "Ancien Compte");
        ancienUtilisateur.MarkAsCreated(null, DateTime.UtcNow);
        await depot.AddAsync(ancienUtilisateur);

        var connexion = await baseDeTest.Obtenir<IAuthService>().AuthentifierAsync("ancien", "Ancien2025");
        var relu = await depot.GetByNomUtilisateurAsync("ancien");

        Assert.True(connexion.IsSuccess);
        Assert.StartsWith("PBKDF2-SHA256$", relu!.MotDePasseHash);
    }

    [Fact]
    public async Task CreationUtilisateur_ReserveeALAdministrateur()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        var utilisateurService = baseDeTest.Obtenir<IUtilisateurService>();

        baseDeTest.ConnecterEnTantQue(RoleUtilisateur.Secretaire);
        var parSecretaire = await utilisateurService.CreerAsync("pirate", "Pirate", "Motdepasse1", RoleUtilisateur.Admin);

        baseDeTest.ConnecterEnTantQue(RoleUtilisateur.Admin);
        var parAdministrateur = await utilisateurService.CreerAsync("secretaire1", "Secrétaire Un", "Motdepasse1", RoleUtilisateur.Secretaire);
        var motDePasseTropFaible = await utilisateurService.CreerAsync("secretaire2", "Secrétaire Deux", "123", RoleUtilisateur.Secretaire);

        Assert.Equal("Forbidden", parSecretaire.Error.Code);
        Assert.True(parAdministrateur.IsSuccess);
        Assert.True(parAdministrateur.Value.DoitChangerMotDePasse);
        Assert.True(motDePasseTropFaible.IsFailure);
    }
}
