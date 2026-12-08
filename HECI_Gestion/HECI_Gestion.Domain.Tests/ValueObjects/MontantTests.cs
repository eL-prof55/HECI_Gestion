using System.Globalization;
using HECI_Gestion.Domain.ValueObjects;

namespace HECI_Gestion.Domain.Tests.ValueObjects;

public class MontantTests
{
    [Fact]
    public void From_AvecValeurPositive_CreeCorrectement()
    {
        var montant = Montant.From(150000);
        Assert.Equal(150000, montant.Valeur);
    }

    [Fact]
    public void From_AvecValeurNegative_LanceException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Montant.From(-100));
    }

    [Fact]
    public void Addition_Fonctionne()
    {
        var resultat = Montant.From(10000) + Montant.From(5000);
        Assert.Equal(15000, resultat.Valeur);
    }

    [Fact]
    public void Soustraction_NeProduitPasDeNegatif()
    {
        var resultat = Montant.From(3000) - Montant.From(5000);
        Assert.Equal(0, resultat.Valeur);
    }

    [Fact]
    public void Comparaisons_Fonctionnent()
    {
        var petit = Montant.From(1000);
        var grand = Montant.From(2000);

        Assert.True(petit < grand);
        Assert.True(grand > petit);
        Assert.True(petit <= grand);
        Assert.True(grand >= petit);
    }

    [Fact]
    public void ToString_AfficheLeMontantFormateEnFcfa()
    {
        var texteAttendu = 150000.ToString("N0", CultureInfo.GetCultureInfo("fr-FR")) + " FCFA";

        Assert.Equal(texteAttendu, Montant.From(150000).ToString());
        Assert.DoesNotContain("NO", Montant.From(150000).ToString());
    }
}
