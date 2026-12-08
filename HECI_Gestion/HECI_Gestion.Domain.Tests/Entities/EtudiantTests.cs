using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Domain.Tests.Entities;

public class EtudiantTests
{
    [Fact]
    public void Creer_ConserveLeSecondTelephone()
    {
        var etudiant = Etudiant.Creer("hec-001", "mbarga", "Élodie", "F", telephone1: "690000001", telephone2: "690000002");

        Assert.Equal("HEC-001", etudiant.Matricule);
        Assert.Equal("MBARGA", etudiant.Nom);
        Assert.Equal("690000002", etudiant.Telephone2);
        Assert.Equal("ELODIE", etudiant.PrenomsNormalise);
    }

    [Fact]
    public void Creer_AccepteLeSexeEnMinuscule()
    {
        var etudiant = Etudiant.Creer("HEC-002", "Nom", "Prenom", "m");
        Assert.Equal("M", etudiant.Sexe);
    }

    [Fact]
    public void ModifierInformationsPersonnelles_ValideCommeALaCreation()
    {
        var etudiant = Etudiant.Creer("HEC-003", "Nom", "Prenom", "M");

        Assert.Throws<ArgumentException>(() => etudiant.ModifierInformationsPersonnelles(
            "", "Prenom", "M", null, null, null, null, null, null, null, null));

        Assert.Throws<ArgumentException>(() => etudiant.ModifierInformationsPersonnelles(
            "Nom", "Prenom", "X", null, null, null, null, null, null, null, null));
    }

    [Fact]
    public void ChampsFacultatifsVides_DeviennentNull()
    {
        var etudiant = Etudiant.Creer("HEC-004", "Nom", "Prenom", "M", email: "   ");
        Assert.Null(etudiant.Email);
    }
}
