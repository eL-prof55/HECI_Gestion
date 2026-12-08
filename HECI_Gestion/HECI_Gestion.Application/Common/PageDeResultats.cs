namespace HECI_Gestion.Application.Common;

public sealed record PageDeResultats<T>(IReadOnlyList<T> Elements, int NumeroPage, int TailleDePage, int NombreTotal)
{
    public int NombreDePages => NombreTotal == 0 ? 1 : (NombreTotal + TailleDePage - 1) / TailleDePage;
    public bool APagePrecedente => NumeroPage > 1;
    public bool APageSuivante => NumeroPage < NombreDePages;
    public int PremierElementAffiche => Elements.Count == 0 ? 0 : (NumeroPage - 1) * TailleDePage + 1;
    public int DernierElementAffiche => Elements.Count == 0 ? 0 : PremierElementAffiche + Elements.Count - 1;
}

public static class Pagination
{
    public const int TailleDePageParDefaut = 25;

    /// <summary>Ramène le numéro demandé entre 1 et la dernière page existante.</summary>
    public static int NumeroPageValide(int numeroPageDemande, int nombreTotal, int tailleDePage)
    {
        VerifierTailleDePage(tailleDePage);
        var nombreDePages = nombreTotal == 0 ? 1 : (nombreTotal + tailleDePage - 1) / tailleDePage;
        return Math.Clamp(numeroPageDemande, 1, nombreDePages);
    }

    public static PageDeResultats<T> Decouper<T>(IReadOnlyList<T> tousLesElements, int numeroPageDemande, int tailleDePage)
    {
        var numeroPage = NumeroPageValide(numeroPageDemande, tousLesElements.Count, tailleDePage);
        var elementsDeLaPage = tousLesElements
            .Skip((numeroPage - 1) * tailleDePage)
            .Take(tailleDePage)
            .ToList();

        return new PageDeResultats<T>(elementsDeLaPage, numeroPage, tailleDePage, tousLesElements.Count);
    }

    public static void VerifierTailleDePage(int tailleDePage)
    {
        if (tailleDePage <= 0)
            throw new ArgumentOutOfRangeException(nameof(tailleDePage), "La taille de page doit être positive.");
    }
}
