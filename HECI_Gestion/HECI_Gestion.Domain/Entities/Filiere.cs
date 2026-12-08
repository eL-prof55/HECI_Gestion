namespace HECI_Gestion.Domain.Entities;

public class Filiere : BaseEntity
{
    public Guid PantheonId { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Libelle { get; private set; } = string.Empty;
    public bool EstActive { get; private set; } = true;

    public Pantheon? Pantheon { get; private set; }

    private Filiere() { }

    public static Filiere Creer(Guid pantheonId, string code, string libelle)
    {
        if (pantheonId == Guid.Empty)
            throw new ArgumentException("Le Panthéon est obligatoire.");

        ValiderCodeEtLibelle(code, libelle);

        return new Filiere
        {
            PantheonId = pantheonId,
            Code = code.Trim().ToUpperInvariant(),
            Libelle = libelle.Trim(),
            EstActive = true
        };
    }

    public void Modifier(string code, string libelle)
    {
        ValiderCodeEtLibelle(code, libelle);

        Code = code.Trim().ToUpperInvariant();
        Libelle = libelle.Trim();
    }

    public void Desactiver() => EstActive = false;
    public void Reactiver() => EstActive = true;

    private static void ValiderCodeEtLibelle(string code, string libelle)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Le code est obligatoire.");
        if (code.Trim().Length > 20)
            throw new ArgumentException("Le code ne doit pas dépasser 20 caractères.");
        if (string.IsNullOrWhiteSpace(libelle))
            throw new ArgumentException("Le libellé est obligatoire.");
    }
}
