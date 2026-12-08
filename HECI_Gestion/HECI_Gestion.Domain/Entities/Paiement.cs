using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Domain.Entities;

public class Paiement : BaseEntity
{
    public Guid InscriptionId { get; private set; }
    public int Montant { get; private set; }               // FCFA
    public DateTime DatePaiement { get; private set; }
    public string? Reference { get; private set; }
    public string? Commentaire { get; private set; }
    public StatutPaiement Statut { get; private set; } = StatutPaiement.Valide;

    public Guid? AnnulePar { get; private set; }
    public string? MotifAnnulation { get; private set; }
    public DateTime? DateAnnulation { get; private set; }

    public Inscription? Inscription { get; private set; }

    public bool EstValide => Statut == StatutPaiement.Valide;

    private Paiement() { }

    public static Paiement Creer(
        Guid inscriptionId,
        int montant,
        DateTime datePaiement,
        string? reference = null,
        string? commentaire = null)
    {
        if (inscriptionId == Guid.Empty)
            throw new ArgumentException("L'inscription est obligatoire.");

        if (montant <= 0)
            throw new ArgumentOutOfRangeException(nameof(montant), "Le montant doit être positif.");

        return new Paiement
        {
            InscriptionId = inscriptionId,
            Montant = montant,
            DatePaiement = datePaiement.Date,
            Reference = string.IsNullOrWhiteSpace(reference) ? null : reference.Trim(),
            Commentaire = string.IsNullOrWhiteSpace(commentaire) ? null : commentaire.Trim(),
            Statut = StatutPaiement.Valide
        };
    }

    public void Annuler(Guid utilisateurId, string motif, DateTime utcNow)
    {
        if (Statut == StatutPaiement.Annule)
            throw new InvalidOperationException("Ce paiement est déjà annulé.");

        if (string.IsNullOrWhiteSpace(motif))
            throw new ArgumentException("Le motif d'annulation est obligatoire.");

        Statut = StatutPaiement.Annule;
        AnnulePar = utilisateurId;
        MotifAnnulation = motif.Trim();
        DateAnnulation = utcNow;
    }
}
