using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Domain.Entities;

public class Inscription : BaseEntity
{
    public Guid EtudiantId { get; private set; }
    public Guid AnneeScolaireId { get; private set; }
    public Guid FiliereId { get; private set; }
    public Guid NiveauId { get; private set; }

    public DateTime DateInscription { get; private set; }
    public StatutInscription Statut { get; private set; }
    public TypeInscription Type { get; private set; } = TypeInscription.Nouvelle;

    public Guid? InscriptionPrecedenteId { get; private set; }
    public Guid? NiveauPrecedentId { get; private set; }
    public Guid? NiveauSuivantProposeId { get; private set; }

    /// <summary>Tarif appliqué à l'inscription (FCFA), conservé même si le tarif général change ensuite.</summary>
    public int? MontantAttendu { get; private set; }

    public Etudiant? Etudiant { get; private set; }
    public AnneeScolaire? AnneeScolaire { get; private set; }
    public Filiere? Filiere { get; private set; }
    public Niveau? Niveau { get; private set; }

    public bool EstAnnulee => Statut == StatutInscription.Annulee;

    private Inscription() { }

    public static Inscription CreerNouvelle(
        Guid etudiantId,
        Guid anneeScolaireId,
        Guid filiereId,
        Guid niveauId,
        DateTime dateInscription)
    {
        ValiderIdentifiants(etudiantId, anneeScolaireId, filiereId, niveauId);

        return new Inscription
        {
            EtudiantId = etudiantId,
            AnneeScolaireId = anneeScolaireId,
            FiliereId = filiereId,
            NiveauId = niveauId,
            DateInscription = dateInscription.Date,
            Statut = StatutInscription.Active,
            Type = TypeInscription.Nouvelle
        };
    }

    public static Inscription CreerReinscription(
        Guid etudiantId,
        Guid anneeScolaireId,
        Guid filiereId,
        Guid niveauId,
        Guid inscriptionPrecedenteId,
        Guid? niveauPrecedentId,
        DateTime dateInscription)
    {
        ValiderIdentifiants(etudiantId, anneeScolaireId, filiereId, niveauId);

        return new Inscription
        {
            EtudiantId = etudiantId,
            AnneeScolaireId = anneeScolaireId,
            FiliereId = filiereId,
            NiveauId = niveauId,
            DateInscription = dateInscription.Date,
            Statut = StatutInscription.Active,
            Type = TypeInscription.Reinscription,
            InscriptionPrecedenteId = inscriptionPrecedenteId,
            NiveauPrecedentId = niveauPrecedentId
        };
    }

    public void ChangerStatut(StatutInscription nouveauStatut)
    {
        Statut = nouveauStatut;
    }

    public void DefinirMontantAttendu(int? montantAttendu)
    {
        if (montantAttendu is < 0)
            throw new ArgumentOutOfRangeException(nameof(montantAttendu), "Le montant attendu ne peut pas être négatif.");

        MontantAttendu = montantAttendu;
    }

    public void ProposerNiveauSuivant(Guid niveauId)
    {
        NiveauSuivantProposeId = niveauId;
    }

    private static void ValiderIdentifiants(Guid etudiantId, Guid anneeScolaireId, Guid filiereId, Guid niveauId)
    {
        if (etudiantId == Guid.Empty)
            throw new ArgumentException("L'étudiant est obligatoire.");
        if (anneeScolaireId == Guid.Empty)
            throw new ArgumentException("L'année scolaire est obligatoire.");
        if (filiereId == Guid.Empty)
            throw new ArgumentException("La filière est obligatoire.");
        if (niveauId == Guid.Empty)
            throw new ArgumentException("Le niveau est obligatoire.");
    }
}
