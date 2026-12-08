using HECI_Gestion.Domain.Services;

namespace HECI_Gestion.Domain.Tests.Services;

public class SituationFinanciereTests
{
    [Theory]
    [InlineData(300000, 0, StatutFinancier.NonPaye, 300000, 0)]
    [InlineData(300000, 100000, StatutFinancier.Partiel, 200000, 0)]
    [InlineData(300000, 300000, StatutFinancier.Complet, 0, 0)]
    [InlineData(300000, 350000, StatutFinancier.Complet, 0, 50000)]
    public void CalculeLeResteLeTropPercuEtLeStatut(int montantAttendu, int montantPaye, StatutFinancier statutAttendu, int resteAttendu, int tropPercuAttendu)
    {
        var situation = new SituationFinanciere(montantAttendu, montantPaye);

        Assert.Equal(statutAttendu, situation.Statut);
        Assert.Equal(resteAttendu, situation.ResteAPayer);
        Assert.Equal(tropPercuAttendu, situation.TropPercu);
    }

    [Fact]
    public void SansTarif_StatutTarifNonDefini_EtAucunResteCalcule()
    {
        var situation = new SituationFinanciere(null, 50000);

        Assert.Equal(StatutFinancier.TarifNonDefini, situation.Statut);
        Assert.Equal(0, situation.ResteAPayer);
        Assert.Equal("Tarif non défini", situation.LibelleStatut);
    }
}
