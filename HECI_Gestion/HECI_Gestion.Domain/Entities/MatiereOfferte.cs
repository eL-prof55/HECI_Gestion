namespace HECI_Gestion.Domain.Entities;

public class MatiereOfferte : BaseEntity
{
    public Guid AnneeScolaireId { get; private set; }
    public Guid FiliereId { get; private set; }
    public Guid NiveauId { get; private set; }
    public Guid MatiereId { get; private set; }
    public int Coefficient { get; private set; }   // stocké en centièmes (ex: 150 = 1.5)
    public int VolumeHoraire { get; private set; }

    public AnneeScolaire? AnneeScolaire { get; private set; }
    public Filiere? Filiere { get; private set; }
    public Niveau? Niveau { get; private set; }
    public Matiere? Matiere { get; private set; }

    private MatiereOfferte() { }

    public static MatiereOfferte Creer(
        Guid anneeScolaireId, Guid filiereId, Guid niveauId, Guid matiereId,
        int coefficient, int volumeHoraire = 0)
    {
        if (anneeScolaireId == Guid.Empty || filiereId == Guid.Empty
            || niveauId == Guid.Empty || matiereId == Guid.Empty)
            throw new ArgumentException("L'année, la filière, le niveau et la matière sont obligatoires.");

        if (coefficient <= 0)
            throw new ArgumentOutOfRangeException(nameof(coefficient), "Le coefficient doit être supérieur à 0.");

        if (volumeHoraire < 0)
            throw new ArgumentOutOfRangeException(nameof(volumeHoraire), "Le volume horaire ne peut pas être négatif.");

        return new MatiereOfferte
        {
            AnneeScolaireId = anneeScolaireId,
            FiliereId = filiereId,
            NiveauId = niveauId,
            MatiereId = matiereId,
            Coefficient = coefficient,
            VolumeHoraire = volumeHoraire
        };
    }

    public bool AppartientALaClasse(Guid anneeScolaireId, Guid filiereId, Guid niveauId)
        => AnneeScolaireId == anneeScolaireId && FiliereId == filiereId && NiveauId == niveauId;
}
