using HECI_Gestion.Application.Common;

namespace HECI_Gestion.Application.Tests.Common;

public class PaginationTests
{
    private static readonly IReadOnlyList<int> CinquanteSeptElements = Enumerable.Range(1, 57).ToList();

    [Fact]
    public void PremierePage_ContientLesPremiersElements()
    {
        var page = Pagination.Decouper(CinquanteSeptElements, 1, 25);

        Assert.Equal(Enumerable.Range(1, 25), page.Elements);
        Assert.Equal(3, page.NombreDePages);
        Assert.False(page.APagePrecedente);
        Assert.True(page.APageSuivante);
    }

    [Fact]
    public void DernierePage_ContientLeReste()
    {
        var page = Pagination.Decouper(CinquanteSeptElements, 3, 25);

        Assert.Equal(new[] { 51, 52, 53, 54, 55, 56, 57 }, page.Elements);
        Assert.Equal(51, page.PremierElementAffiche);
        Assert.Equal(57, page.DernierElementAffiche);
        Assert.False(page.APageSuivante);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-4, 1)]
    [InlineData(99, 3)]
    public void NumeroDePageHorsLimites_EstRamenePageExistante(int numeroDemande, int numeroAttendu)
    {
        Assert.Equal(numeroAttendu, Pagination.Decouper(CinquanteSeptElements, numeroDemande, 25).NumeroPage);
    }

    [Fact]
    public void ListeVide_UnePageSansBoutonsActifs()
    {
        var page = Pagination.Decouper(Array.Empty<int>(), 1, 25);

        Assert.Equal(1, page.NombreDePages);
        Assert.Equal(0, page.PremierElementAffiche);
        Assert.False(page.APagePrecedente);
        Assert.False(page.APageSuivante);
    }

    [Fact]
    public void TailleDePageNulle_EstRefusee()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Pagination.Decouper(CinquanteSeptElements, 1, 0));
    }
}
