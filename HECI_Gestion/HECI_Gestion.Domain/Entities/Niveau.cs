namespace HECI_Gestion.Domain.Entities;

public class Niveau : BaseEntity
{
    public int Ordre { get; private set; }               // 1, 2, 3...
    public string Libelle { get; private set; } = string.Empty;
    public bool EstActif { get; private set; } = true;

    private Niveau() { }

    public static Niveau Creer(int ordre, string libelle)
    {
        if (ordre < 1)
            throw new ArgumentOutOfRangeException(nameof(ordre), "L'ordre doit être supérieur à 0.");

        ValiderLibelle(libelle);

        return new Niveau
        {
            Ordre = ordre,
            Libelle = libelle.Trim(),
            EstActif = true
        };
    }

    public void Modifier(string libelle)
    {
        ValiderLibelle(libelle);
        Libelle = libelle.Trim();
    }

    public void Desactiver() => EstActif = false;
    public void Reactiver() => EstActif = true;

    private static void ValiderLibelle(string libelle)
    {
        if (string.IsNullOrWhiteSpace(libelle))
            throw new ArgumentException("Le libellé est obligatoire.");
        if (libelle.Trim().Length > 50)
            throw new ArgumentException("Le libellé ne doit pas dépasser 50 caractères.");
    }
}
