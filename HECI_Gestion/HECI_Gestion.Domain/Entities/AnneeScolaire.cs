using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Domain.Entities;

public class AnneeScolaire : BaseEntity
{
    public string Libelle { get; private set; } = string.Empty;          // Ex: "2025-2026"
    public DateTime DateDebut { get; private set; }
    public DateTime DateFin { get; private set; }
    public StatutAnneeScolaire Statut { get; private set; }
    public bool EstVerrouillee { get; private set; }

    public bool EstModifiable => !EstVerrouillee;

    private AnneeScolaire() { }

    public static AnneeScolaire Creer(string libelle, DateTime dateDebut, DateTime dateFin)
    {
        if (string.IsNullOrWhiteSpace(libelle))
            throw new ArgumentException("Le libellé est obligatoire.", nameof(libelle));

        if (libelle.Trim().Length > 20)
            throw new ArgumentException("Le libellé ne doit pas dépasser 20 caractères.", nameof(libelle));

        if (dateFin <= dateDebut)
            throw new ArgumentException("La date de fin doit être postérieure à la date de début.");

        return new AnneeScolaire
        {
            Libelle = libelle.Trim(),
            DateDebut = dateDebut.Date,
            DateFin = dateFin.Date,
            Statut = StatutAnneeScolaire.Prevue,
            EstVerrouillee = false
        };
    }

    public void Activer()
    {
        if (Statut == StatutAnneeScolaire.Cloturee)
            throw new InvalidOperationException("Impossible d'activer une année déjà clôturée.");

        Statut = StatutAnneeScolaire.Active;
        EstVerrouillee = false;
    }

    public void Cloturer()
    {
        Statut = StatutAnneeScolaire.Cloturee;
        EstVerrouillee = true;
    }

    public void Deverrouiller(string motif)
    {
        if (string.IsNullOrWhiteSpace(motif))
            throw new ArgumentException("Un motif est obligatoire pour déverrouiller.", nameof(motif));

        EstVerrouillee = false;
    }

    public void Verrouiller()
    {
        EstVerrouillee = true;
    }
}
