using HECI_Gestion.Application.Inscriptions;
using HECI_Gestion.Application.Tests.Doublures;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Application.Tests.Inscriptions;

public class InscriptionServiceTests
{
    private readonly DepotAnneesEnMemoire _depotAnnees = new();
    private readonly DepotEtudiantsEnMemoire _depotEtudiants = new();
    private readonly DepotFilieresEnMemoire _depotFilieres = new();
    private readonly DepotNiveauxEnMemoire _depotNiveaux = new();
    private readonly DepotInscriptionsEnMemoire _depotInscriptions = new();
    private readonly DepotTarifsEnMemoire _depotTarifs = new();
    private readonly InscriptionService _service;

    private readonly Etudiant _etudiant = Etudiant.Creer("HEC-100", "Ndongo", "Paul", "M");
    private readonly AnneeScolaire _annee = AnneeScolaire.Creer("2026-2027", new DateTime(2026, 9, 1), new DateTime(2027, 7, 31));
    private readonly Filiere _filiere = Filiere.Creer(Guid.NewGuid(), "INFO", "Informatique");
    private readonly Niveau _niveau = Niveau.Creer(1, "Licence 1");

    public InscriptionServiceTests()
    {
        _depotEtudiants.Etudiants.Add(_etudiant);
        _depotAnnees.Annees.Add(_annee);
        _depotFilieres.Filieres.Add(_filiere);
        _depotNiveaux.Niveaux.Add(_niveau);

        _service = new InscriptionService(_depotInscriptions, _depotEtudiants, _depotAnnees, _depotFilieres, _depotNiveaux, _depotTarifs,
            new AuditEnMemoire(), new HorlogeFixe(), UtilisateurConnecteDeTest.Secretaire());
    }

    [Fact]
    public async Task InscrireNouveau_DeuxFoisLaMemeAnnee_EstRefuse()
    {
        var premiere = await _service.InscrireNouveauAsync(_etudiant.Id, _annee.Id, _filiere.Id, _niveau.Id, DateTime.Today);
        var seconde = await _service.InscrireNouveauAsync(_etudiant.Id, _annee.Id, _filiere.Id, _niveau.Id, DateTime.Today);

        Assert.True(premiere.IsSuccess);
        Assert.True(seconde.IsFailure);
        Assert.Equal("Conflict", seconde.Error.Code);
    }

    [Fact]
    public async Task InscrireNouveau_ApresAnnulation_EstPossible()
    {
        var premiere = await _service.InscrireNouveauAsync(_etudiant.Id, _annee.Id, _filiere.Id, _niveau.Id, DateTime.Today);
        premiere.Value.ChangerStatut(StatutInscription.Annulee);

        var nouvelle = await _service.InscrireNouveauAsync(_etudiant.Id, _annee.Id, _filiere.Id, _niveau.Id, DateTime.Today);

        Assert.True(nouvelle.IsSuccess);
    }

    [Fact]
    public async Task InscrireNouveau_ConserveLeTarifApplique()
    {
        _depotTarifs.Tarifs.Add(TarifScolarite.Creer(_annee.Id, _niveau.Id, 350000));

        var inscription = (await _service.InscrireNouveauAsync(_etudiant.Id, _annee.Id, _filiere.Id, _niveau.Id, DateTime.Today)).Value;
        _depotTarifs.Tarifs.Clear();
        _depotTarifs.Tarifs.Add(TarifScolarite.Creer(_annee.Id, _niveau.Id, 999999));

        Assert.Equal(350000, inscription.MontantAttendu);
    }

    [Fact]
    public async Task InscrireNouveau_SansTarif_MontantAttenduNonDefini()
    {
        var inscription = (await _service.InscrireNouveauAsync(_etudiant.Id, _annee.Id, _filiere.Id, _niveau.Id, DateTime.Today)).Value;
        Assert.Null(inscription.MontantAttendu);
    }

    [Fact]
    public async Task ChangerStatut_ParUneSecretaire_EstAutorise()
    {
        var inscription = (await _service.InscrireNouveauAsync(_etudiant.Id, _annee.Id, _filiere.Id, _niveau.Id, DateTime.Today)).Value;

        var resultat = await _service.ChangerStatutAsync(inscription.Id, StatutInscription.Suspendue, "Retard de dossier");

        Assert.True(resultat.IsSuccess);
        Assert.Equal(StatutInscription.Suspendue, inscription.Statut);
    }

    [Fact]
    public async Task InscrireNouveau_FiliereDesactivee_EstRefuse()
    {
        _filiere.Desactiver();

        var resultat = await _service.InscrireNouveauAsync(_etudiant.Id, _annee.Id, _filiere.Id, _niveau.Id, DateTime.Today);

        Assert.True(resultat.IsFailure);
    }

    [Fact]
    public async Task InscrireNouveau_AnneeVerrouillee_EstRefuse()
    {
        _annee.Cloturer();

        var resultat = await _service.InscrireNouveauAsync(_etudiant.Id, _annee.Id, _filiere.Id, _niveau.Id, DateTime.Today);

        Assert.True(resultat.IsFailure);
        Assert.Equal("Conflict", resultat.Error.Code);
    }

    [Fact]
    public async Task Reinscrire_ReprendLeNiveauPrecedent_EtVerifieLEtudiant()
    {
        var anneeSuivante = AnneeScolaire.Creer("2027-2028", new DateTime(2027, 9, 1), new DateTime(2028, 7, 31));
        _depotAnnees.Annees.Add(anneeSuivante);
        var niveauSuivant = Niveau.Creer(2, "Licence 2");
        _depotNiveaux.Niveaux.Add(niveauSuivant);
        var autreEtudiant = Etudiant.Creer("HEC-101", "Autre", "Etudiant", "F");
        _depotEtudiants.Etudiants.Add(autreEtudiant);

        var precedente = await _service.InscrireNouveauAsync(_etudiant.Id, _annee.Id, _filiere.Id, _niveau.Id, DateTime.Today);

        var refusee = await _service.ReinscrireAsync(autreEtudiant.Id, anneeSuivante.Id, _filiere.Id, niveauSuivant.Id,
            precedente.Value.Id, DateTime.Today);
        var acceptee = await _service.ReinscrireAsync(_etudiant.Id, anneeSuivante.Id, _filiere.Id, niveauSuivant.Id,
            precedente.Value.Id, DateTime.Today);

        Assert.True(refusee.IsFailure);
        Assert.True(acceptee.IsSuccess);
        Assert.Equal(_niveau.Id, acceptee.Value.NiveauPrecedentId);
        Assert.Equal(TypeInscription.Reinscription, acceptee.Value.Type);
    }
}
