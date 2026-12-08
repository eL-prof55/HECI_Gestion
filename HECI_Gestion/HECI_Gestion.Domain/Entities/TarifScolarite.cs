namespace HECI_Gestion.Domain.Entities;

public class TarifScolarite : BaseEntity
{
    public Guid AnneeScolaireId { get; private set; }
    public Guid? PantheonId { get; private set; }
    public Guid? FiliereId { get; private set; }
    public Guid NiveauId { get; private set; }
    public int Montant { get; private set; }   // en FCFA (entier)

    public AnneeScolaire? AnneeScolaire { get; private set; }
    public Pantheon? Pantheon { get; private set; }
    public Filiere? Filiere { get; private set; }
    public Niveau? Niveau { get; private set; }

    private TarifScolarite() { }

    public static TarifScolarite Creer(
        Guid anneeScolaireId,
        Guid niveauId,
        int montant,
        Guid? pantheonId = null,
        Guid? filiereId = null)
    {
        if (anneeScolaireId == Guid.Empty)
            throw new ArgumentException("L'année scolaire est obligatoire.");
        if (niveauId == Guid.Empty)
            throw new ArgumentException("Le niveau est obligatoire.");
        if (montant < 0)
            throw new ArgumentOutOfRangeException(nameof(montant), "Le montant ne peut pas être négatif.");

        return new TarifScolarite
        {
            AnneeScolaireId = anneeScolaireId,
            NiveauId = niveauId,
            Montant = montant,
            PantheonId = pantheonId,
            FiliereId = filiereId
        };
    }
}
