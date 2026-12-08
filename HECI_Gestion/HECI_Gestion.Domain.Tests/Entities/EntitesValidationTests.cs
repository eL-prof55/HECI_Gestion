using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Domain.Tests.Entities;

public class EntitesValidationTests
{
    [Fact]
    public void Matiere_SansCode_EstRefusee()
    {
        Assert.Throws<ArgumentException>(() => Matiere.Creer("", "Mathématiques"));
    }

    [Fact]
    public void Niveau_SansLibelle_EstRefuse()
    {
        Assert.Throws<ArgumentException>(() => Niveau.Creer(1, "  "));
    }

    [Fact]
    public void Filiere_ModifierAvecCodeVide_EstRefusee()
    {
        var filiere = Filiere.Creer(Guid.NewGuid(), "INFO", "Informatique");
        Assert.Throws<ArgumentException>(() => filiere.Modifier("", "Informatique"));
    }

    [Fact]
    public void Note_HorsBornes_EstRefusee()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Note.Creer(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), noteSur20Centiemes: 2050));
    }

    [Fact]
    public void Note_EstIdentiqueA_IgnoreLesEspacesDeLAppreciation()
    {
        var note = Note.Creer(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1200, false, "Bien");
        Assert.True(note.EstIdentiqueA(1200, false, " Bien "));
        Assert.False(note.EstIdentiqueA(1300, false, "Bien"));
    }

    [Fact]
    public void Paiement_Annuler_EnregistreLaDateFournie()
    {
        var paiement = Paiement.Creer(Guid.NewGuid(), 50000, DateTime.Today);
        var dateAnnulation = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

        paiement.Annuler(Guid.NewGuid(), "Erreur de saisie", dateAnnulation);

        Assert.Equal(StatutPaiement.Annule, paiement.Statut);
        Assert.False(paiement.EstValide);
        Assert.Equal(dateAnnulation, paiement.DateAnnulation);
        Assert.Throws<InvalidOperationException>(() => paiement.Annuler(Guid.NewGuid(), "Encore", dateAnnulation));
    }

    [Fact]
    public void AnneeScolaire_Cloturee_EstVerrouilleeEtNonModifiable()
    {
        var annee = AnneeScolaire.Creer("2025-2026", new DateTime(2025, 9, 1), new DateTime(2026, 7, 31));
        annee.Activer();
        annee.Cloturer();

        Assert.False(annee.EstModifiable);
        Assert.Throws<InvalidOperationException>(() => annee.Activer());

        annee.Deverrouiller("Correction d'une note");
        Assert.True(annee.EstModifiable);
    }

    [Fact]
    public void Utilisateur_VerrouilleApresLeNombreMaximumDEchecs()
    {
        var maintenant = new DateTime(2026, 12, 4, 8, 0, 0, DateTimeKind.Utc);
        var utilisateur = Utilisateur.Creer("Secretaire1", "hash", "Secrétaire Un");

        for (var tentative = 0; tentative < 4; tentative++)
            utilisateur.EnregistrerEchecConnexion(maintenant, 5, TimeSpan.FromMinutes(5));
        Assert.False(utilisateur.EstVerrouilleA(maintenant));

        utilisateur.EnregistrerEchecConnexion(maintenant, 5, TimeSpan.FromMinutes(5));
        Assert.True(utilisateur.EstVerrouilleA(maintenant.AddMinutes(4)));
        Assert.False(utilisateur.EstVerrouilleA(maintenant.AddMinutes(6)));
        Assert.Equal("secretaire1", utilisateur.NomUtilisateur);
    }
}
