namespace HECI_Gestion.Domain.Entities;

public class Note : BaseEntity
{
    public const int NoteMaximumEnCentiemes = 2000;

    public Guid InscriptionId { get; private set; }
    public Guid MatiereOfferteId { get; private set; }
    public Guid SemestreId { get; private set; }

    public int? NoteSur20 { get; private set; }     // stocké en centièmes (1450 = 14.50)
    public bool EstAbsent { get; private set; }
    public string? Appreciation { get; private set; }

    public Inscription? Inscription { get; private set; }
    public MatiereOfferte? MatiereOfferte { get; private set; }
    public Semestre? Semestre { get; private set; }

    private Note() { }

    public static Note Creer(
        Guid inscriptionId,
        Guid matiereOfferteId,
        Guid semestreId,
        int? noteSur20Centiemes = null,
        bool estAbsent = false,
        string? appreciation = null)
    {
        ValiderNote(noteSur20Centiemes);

        return new Note
        {
            InscriptionId = inscriptionId,
            MatiereOfferteId = matiereOfferteId,
            SemestreId = semestreId,
            NoteSur20 = noteSur20Centiemes,
            EstAbsent = estAbsent,
            Appreciation = TexteOuNull(appreciation)
        };
    }

    public void ModifierNote(int? noteSur20Centiemes, bool estAbsent, string? appreciation)
    {
        ValiderNote(noteSur20Centiemes);

        NoteSur20 = noteSur20Centiemes;
        EstAbsent = estAbsent;
        Appreciation = TexteOuNull(appreciation);
    }

    public bool EstIdentiqueA(int? noteSur20Centiemes, bool estAbsent, string? appreciation)
        => NoteSur20 == noteSur20Centiemes
           && EstAbsent == estAbsent
           && Appreciation == TexteOuNull(appreciation);

    private static void ValiderNote(int? noteSur20Centiemes)
    {
        if (noteSur20Centiemes is < 0 or > NoteMaximumEnCentiemes)
            throw new ArgumentOutOfRangeException(nameof(noteSur20Centiemes), "La note doit être entre 0 et 20.");
    }

    private static string? TexteOuNull(string? texte)
        => string.IsNullOrWhiteSpace(texte) ? null : texte.Trim();
}
