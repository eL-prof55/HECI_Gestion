namespace HECI_Gestion.Infrastructure.Pdf;

/// <summary>Logo HECI (fond blanc) intégré à la DLL, imprimé en tête des documents.</summary>
public static class LogoEtablissement
{
    private const string FinDuNomDeRessource = "LogoHeciFondBlanc.png";

    private static readonly Lazy<byte[]> Contenu = new(ChargerDepuisLesRessources);

    public static byte[] ContenuPng => Contenu.Value;

    private static byte[] ChargerDepuisLesRessources()
    {
        var assembly = typeof(LogoEtablissement).Assembly;
        var nomRessource = assembly.GetManifestResourceNames()
            .FirstOrDefault(nom => nom.EndsWith(FinDuNomDeRessource, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException("Le logo de l'établissement est introuvable dans les ressources.");

        using var flux = assembly.GetManifestResourceStream(nomRessource)!;
        using var copie = new MemoryStream();
        flux.CopyTo(copie);
        return copie.ToArray();
    }
}
