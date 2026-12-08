using HECI_Gestion.Application.Finances;
using HECI_Gestion.Application.Tests.Doublures;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;
using HECI_Gestion.Domain.Services;

namespace HECI_Gestion.Application.Tests.Finances;

public class SituationFinanciereServiceTests
{
    private readonly Guid _anneeId = Guid.NewGuid();
    private readonly Guid _niveauId = Guid.NewGuid();
    private readonly Guid _filiereId = Guid.NewGuid();
    private readonly Guid _autreFiliereId = Guid.NewGuid();
    private readonly DepotInscriptionsEnMemoire _depotInscriptions = new();
    private readonly DepotPaiementsEnMemoire _depotPaiements = new();
    private readonly DepotTarifsEnMemoire _depotTarifs = new();
    private readonly SituationFinanciereService _service;

    public SituationFinanciereServiceTests()
    {
        _service = new SituationFinanciereService(_depotInscriptions, _depotPaiements, _depotTarifs);
    }

    private Inscription AjouterInscription(int? montantAttendu, int montantPaye, Guid? filiereId = null)
    {
        var inscription = Inscription.CreerNouvelle(Guid.NewGuid(), _anneeId, filiereId ?? _filiereId, _niveauId, DateTime.Today);
        inscription.DefinirMontantAttendu(montantAttendu);
        _depotInscriptions.Inscriptions.Add(inscription);
        if (montantPaye > 0)
            _depotPaiements.Paiements.Add(Paiement.Creer(inscription.Id, montantPaye, DateTime.Today));
        return inscription;
    }

    [Fact]
    public async Task FiltreImpayes_ExclutLesSoldesEtLesInscriptionsAnnulees()
    {
        var nonPaye = AjouterInscription(300000, 0);
        var partiel = AjouterInscription(300000, 100000);
        AjouterInscription(300000, 300000);
        var annulee = AjouterInscription(300000, 0);
        annulee.ChangerStatut(StatutInscription.Annulee);

        var resultat = await _service.RechercherAsync(new FiltreSituationFinanciere(_anneeId));

        Assert.Equal(new[] { nonPaye.Id, partiel.Id }, resultat.Lignes.Select(ligne => ligne.InscriptionId));
        Assert.Equal(500000, resultat.TotalResteAPayer);
        Assert.Equal(100000, resultat.TotalPaye);
    }

    [Fact]
    public async Task PaiementAnnule_NestPasCompteDansLeMontantPaye()
    {
        var inscription = AjouterInscription(300000, 300000);
        _depotPaiements.Paiements.Single().Annuler(Guid.NewGuid(), "Erreur de saisie", DateTime.UtcNow);

        var resultat = await _service.RechercherAsync(new FiltreSituationFinanciere(_anneeId));

        Assert.Equal(StatutFinancier.NonPaye, resultat.Lignes.Single(ligne => ligne.InscriptionId == inscription.Id).Situation.Statut);
    }

    [Fact]
    public async Task FiltreFiliereEtStatut_SontCombines()
    {
        AjouterInscription(300000, 100000);
        var partielAutreFiliere = AjouterInscription(300000, 50000, _autreFiliereId);
        AjouterInscription(300000, 0, _autreFiliereId);

        var resultat = await _service.RechercherAsync(
            new FiltreSituationFinanciere(_anneeId, FiliereId: _autreFiliereId, Statut: FiltreStatutFinancier.Partiel));

        Assert.Equal(partielAutreFiliere.Id, Assert.Single(resultat.Lignes).InscriptionId);
    }

    [Fact]
    public async Task AncienneInscriptionSansMontantConserve_UtiliseLeTarifEnVigueur()
    {
        var inscription = AjouterInscription(null, 0);
        _depotTarifs.Tarifs.Add(TarifScolarite.Creer(_anneeId, _niveauId, 250000));

        var situation = await _service.GetSituationInscriptionAsync(inscription.Id);

        Assert.Equal(250000, situation!.MontantAttendu);
        Assert.Equal(250000, situation.ResteAPayer);
    }

    [Fact]
    public async Task SansAucunTarif_LaLigneResteVisibleCommeTarifNonDefini()
    {
        AjouterInscription(null, 0);

        var resultat = await _service.RechercherAsync(new FiltreSituationFinanciere(_anneeId));

        Assert.Equal(StatutFinancier.TarifNonDefini, Assert.Single(resultat.Lignes).Situation.Statut);
    }
}

public class SelectionTarifTests
{
    private readonly Guid _anneeId = Guid.NewGuid();
    private readonly Guid _niveauId = Guid.NewGuid();
    private readonly Guid _pantheonId = Guid.NewGuid();
    private readonly Guid _filiereId = Guid.NewGuid();

    [Fact]
    public void TarifDeLaFiliere_EstPrioritaire()
    {
        var tarifs = new[]
        {
            TarifScolarite.Creer(_anneeId, _niveauId, 100000),
            TarifScolarite.Creer(_anneeId, _niveauId, 200000, pantheonId: _pantheonId),
            TarifScolarite.Creer(_anneeId, _niveauId, 300000, pantheonId: _pantheonId, filiereId: _filiereId)
        };

        Assert.Equal(300000, SelectionTarif.Trouver(tarifs, _niveauId, _filiereId, _pantheonId)!.Montant);
    }

    [Fact]
    public void SansTarifDeFiliere_UtiliseLeTarifDuPantheonPuisLeTarifGeneral()
    {
        var general = TarifScolarite.Creer(_anneeId, _niveauId, 100000);
        var pantheon = TarifScolarite.Creer(_anneeId, _niveauId, 200000, pantheonId: _pantheonId);

        Assert.Equal(200000, SelectionTarif.Trouver(new[] { general, pantheon }, _niveauId, _filiereId, _pantheonId)!.Montant);
        Assert.Equal(100000, SelectionTarif.Trouver(new[] { general }, _niveauId, _filiereId, _pantheonId)!.Montant);
    }

    [Fact]
    public void AutreNiveau_AucunTarif()
    {
        var tarifs = new[] { TarifScolarite.Creer(_anneeId, Guid.NewGuid(), 100000) };
        Assert.Null(SelectionTarif.Trouver(tarifs, _niveauId, _filiereId, _pantheonId));
    }
}
