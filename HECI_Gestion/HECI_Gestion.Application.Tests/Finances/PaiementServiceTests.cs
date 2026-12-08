using HECI_Gestion.Application.Finances;
using HECI_Gestion.Application.Tests.Doublures;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Application.Tests.Finances;

public class PaiementServiceTests
{
    private readonly DepotPaiementsEnMemoire _depotPaiements = new();
    private readonly DepotInscriptionsEnMemoire _depotInscriptions = new();
    private readonly Inscription _inscription =
        Inscription.CreerNouvelle(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), DateTime.Today);

    public PaiementServiceTests()
    {
        _depotInscriptions.Inscriptions.Add(_inscription);
    }

    private PaiementService CreerService(UtilisateurConnecteDeTest utilisateurConnecte)
        => new(_depotPaiements, _depotInscriptions, new AuditEnMemoire(), new HorlogeFixe(), utilisateurConnecte);

    [Fact]
    public async Task Enregistrer_InscriptionInexistante_RenvoieUneErreurAuLieuDePlanter()
    {
        var resultat = await CreerService(UtilisateurConnecteDeTest.Secretaire())
            .EnregistrerAsync(Guid.NewGuid(), 50000, DateTime.Today);

        Assert.True(resultat.IsFailure);
        Assert.Equal("NotFound", resultat.Error.Code);
    }

    [Fact]
    public async Task Enregistrer_InscriptionAnnulee_EstRefuse()
    {
        _inscription.ChangerStatut(StatutInscription.Annulee);

        var resultat = await CreerService(UtilisateurConnecteDeTest.Secretaire())
            .EnregistrerAsync(_inscription.Id, 50000, DateTime.Today);

        Assert.True(resultat.IsFailure);
    }

    [Fact]
    public async Task Enregistrer_MontantNegatif_RenvoieUneErreurDeValidation()
    {
        var resultat = await CreerService(UtilisateurConnecteDeTest.Secretaire())
            .EnregistrerAsync(_inscription.Id, -10, DateTime.Today);

        Assert.True(resultat.IsFailure);
        Assert.Equal("Validation", resultat.Error.Code);
    }

    [Fact]
    public async Task Annuler_ParUneSecretaire_EstRefuse()
    {
        var paiement = (await CreerService(UtilisateurConnecteDeTest.Secretaire())
            .EnregistrerAsync(_inscription.Id, 50000, DateTime.Today)).Value;

        var resultat = await CreerService(UtilisateurConnecteDeTest.Secretaire()).AnnulerAsync(paiement.Id, "Erreur");

        Assert.True(resultat.IsFailure);
        Assert.Equal("Forbidden", resultat.Error.Code);
        Assert.True(paiement.EstValide);
    }

    [Fact]
    public async Task Annuler_ParUnAdministrateur_EnregistreLAuteur_EtSortDuTotal()
    {
        var administrateur = UtilisateurConnecteDeTest.Administrateur();
        var service = CreerService(administrateur);
        var paiementAnnule = (await service.EnregistrerAsync(_inscription.Id, 50000, DateTime.Today)).Value;
        await service.EnregistrerAsync(_inscription.Id, 20000, DateTime.Today);

        var resultat = await service.AnnulerAsync(paiementAnnule.Id, "Chèque refusé");

        Assert.True(resultat.IsSuccess);
        Assert.Equal(administrateur.UserId, paiementAnnule.AnnulePar);
        Assert.Equal(20000, await service.GetTotalPayeAsync(_inscription.Id));
    }
}
