namespace HECI_Gestion.Domain.Entities;

public class Pantheon : BaseEntity
{
    public string Code { get; private set; } = string.Empty;     // MED, IND, COM
    public string Libelle { get; private set; } = string.Empty;  // Médicale, Industrielle, Commerciale

    private Pantheon() { }

    public static Pantheon Creer(string code, string libelle)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Le code est obligatoire.");
        if (string.IsNullOrWhiteSpace(libelle))
            throw new ArgumentException("Le libellé est obligatoire.");

        return new Pantheon
        {
            Code = code.Trim().ToUpperInvariant(),
            Libelle = libelle.Trim()
        };
    }
}
