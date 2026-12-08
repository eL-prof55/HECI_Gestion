using HECI_Gestion.Domain.Common;

namespace HECI_Gestion.Domain.Tests.Common;

public class TexteRechercheTests
{
    [Theory]
    [InlineData("Élodie", "ELODIE")]
    [InlineData("  noël  ", "NOEL")]
    [InlineData("Ndjè", "NDJE")]
    [InlineData("Œuvre", "OEUVRE")]
    [InlineData("françois", "FRANCOIS")]
    public void Normaliser_RetireAccentsEtMetEnMajuscules(string texte, string attendu)
    {
        Assert.Equal(attendu, TexteRecherche.Normaliser(texte));
    }

    [Fact]
    public void Normaliser_TexteVide_RenvoieChaineVide()
    {
        Assert.Equal(string.Empty, TexteRecherche.Normaliser(null));
        Assert.Equal(string.Empty, TexteRecherche.Normaliser("   "));
    }
}
