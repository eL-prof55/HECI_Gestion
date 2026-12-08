using HECI_Gestion.Application.AnneesScolaires;
using HECI_Gestion.Application.Tests.Doublures;
using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Application.Tests.AnneesScolaires;

public class AnneeScolaireServiceTests
{
    private readonly DepotAnneesEnMemoire _depotAnnees = new();

    private AnneeScolaireService CreerService(UtilisateurConnecteDeTest utilisateurConnecte)
        => new(_depotAnnees, new AuditEnMemoire(), new HorlogeFixe(), utilisateurConnecte);

    [Fact]
    public async Task Creer_CreeAussiLesDeuxSemestres()
    {
        var resultat = await CreerService(UtilisateurConnecteDeTest.Secretaire())
            .CreerAsync("2026-2027", new DateTime(2026, 9, 1), new DateTime(2027, 7, 31));

        Assert.True(resultat.IsSuccess);
        Assert.Equal(new[] { 1, 2 }, _depotAnnees.Semestres.Select(semestre => semestre.Numero).OrderBy(numero => numero));
        Assert.All(_depotAnnees.Semestres, semestre => Assert.Equal(resultat.Value.Id, semestre.AnneeScolaireId));
    }

    [Fact]
    public async Task Creer_DatesIncoherentes_RenvoieUneErreurAuLieuDePlanter()
    {
        var resultat = await CreerService(UtilisateurConnecteDeTest.Secretaire())
            .CreerAsync("2026-2027", new DateTime(2027, 7, 31), new DateTime(2026, 9, 1));

        Assert.True(resultat.IsFailure);
        Assert.Empty(_depotAnnees.Annees);
    }

    [Fact]
    public async Task Activer_ParUneSecretaire_EstAutorise_CahierDesCharges()
    {
        var annee = (await CreerService(UtilisateurConnecteDeTest.Secretaire())
            .CreerAsync("2026-2027", new DateTime(2026, 9, 1), new DateTime(2027, 7, 31))).Value;

        var resultat = await CreerService(UtilisateurConnecteDeTest.Secretaire()).ActiverAsync(annee.Id);

        Assert.True(resultat.IsSuccess);
        Assert.Equal(StatutAnneeScolaire.Active, annee.Statut);
    }

    [Fact]
    public async Task Deverrouiller_ParUneSecretaire_EstRefuse()
    {
        var service = CreerService(UtilisateurConnecteDeTest.Secretaire());
        var annee = (await service.CreerAsync("2026-2027", new DateTime(2026, 9, 1), new DateTime(2027, 7, 31))).Value;
        await service.CloturerAsync(annee.Id);

        var resultat = await service.DeverrouillerAsync(annee.Id, "Correction");

        Assert.Equal("Forbidden", resultat.Error.Code);
        Assert.True(annee.EstVerrouillee);
    }

    [Fact]
    public async Task Activer_CloturelAncienneAnneeActive_RegleExistanteConservee()
    {
        var service = CreerService(UtilisateurConnecteDeTest.Administrateur());
        var ancienne = (await service.CreerAsync("2025-2026", new DateTime(2025, 9, 1), new DateTime(2026, 7, 31))).Value;
        var nouvelle = (await service.CreerAsync("2026-2027", new DateTime(2026, 9, 1), new DateTime(2027, 7, 31))).Value;
        await service.ActiverAsync(ancienne.Id);

        var resultat = await service.ActiverAsync(nouvelle.Id);

        Assert.True(resultat.IsSuccess);
        Assert.Equal(StatutAnneeScolaire.Cloturee, ancienne.Statut);
        Assert.Equal(StatutAnneeScolaire.Active, nouvelle.Statut);
    }

    [Fact]
    public async Task Activer_AnneeCloturee_RenvoieUneErreurAuLieuDePlanter()
    {
        var service = CreerService(UtilisateurConnecteDeTest.Administrateur());
        var annee = (await service.CreerAsync("2025-2026", new DateTime(2025, 9, 1), new DateTime(2026, 7, 31))).Value;
        await service.CloturerAsync(annee.Id);

        var resultat = await service.ActiverAsync(annee.Id);

        Assert.True(resultat.IsFailure);
        Assert.Equal("Validation", resultat.Error.Code);
    }
}
