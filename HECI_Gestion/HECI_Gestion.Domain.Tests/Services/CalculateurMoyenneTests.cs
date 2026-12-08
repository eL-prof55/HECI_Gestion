using HECI_Gestion.Domain.Services;

namespace HECI_Gestion.Domain.Tests.Services;

public class CalculateurMoyenneTests
{
    [Fact]
    public void Calculer_PondereParLesCoefficients()
    {
        var notes = new[]
        {
            new NotePonderee(1200, false, 200),  // 12 coef 2
            new NotePonderee(1500, false, 100)   // 15 coef 1
        };

        Assert.Equal(13.00m, CalculateurMoyenne.Calculer(notes));
    }

    [Fact]
    public void Calculer_IgnoreAbsencesEtNotesManquantes_RegleExistanteConservee()
    {
        var notes = new[]
        {
            new NotePonderee(1000, false, 100),
            new NotePonderee(null, true, 300),
            new NotePonderee(null, false, 200)
        };

        Assert.Equal(10.00m, CalculateurMoyenne.Calculer(notes));
    }

    [Fact]
    public void Calculer_SansNote_RenvoieNull()
    {
        Assert.Null(CalculateurMoyenne.Calculer(Array.Empty<NotePonderee>()));
    }

    [Fact]
    public void Calculer_ArrondiADeuxDecimales()
    {
        var notes = new[]
        {
            new NotePonderee(1000, false, 100),
            new NotePonderee(1100, false, 100),
            new NotePonderee(1100, false, 100)
        };

        Assert.Equal(10.67m, CalculateurMoyenne.Calculer(notes));
    }
}
