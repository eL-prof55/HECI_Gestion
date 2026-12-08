using HECI_Gestion.Infrastructure.Pdf;

namespace HECI_Gestion.Infrastructure.Tests;

public class LogoEtablissementTests
{
    [Fact]
    public void LeLogoDuReleveEstIntegreALaDll_EtEstUnPng()
    {
        var signaturePng = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

        var contenu = LogoEtablissement.ContenuPng;

        Assert.True(contenu.Length > 10_000);
        Assert.Equal(signaturePng, contenu.Take(8).ToArray());
    }
}
