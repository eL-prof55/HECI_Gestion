using System;
using System.Collections.Generic;
using System.Text;

namespace HECI_Gestion.Domain.Entities;
/// **Summary:**

/// Journal d’audit immuable. Aucune modification ni suppression autorisée.
///
public class HistoriqueAction
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid? UtilisateurId { get; private set; }
    public string? NomUtilisateur { get; private set; }

    public string Action { get; private set; } = string.Empty;          // Ex: "Paiement.Enregistrer"
    public string Entite { get; private set; } = string.Empty;          // Ex: "Paiement"
    public string? EntiteId { get; private set; }

    public string? AnciennesValeurs { get; private set; }               // JSON
    public string? NouvellesValeurs { get; private set; }               // JSON

    public DateTime DateHeure { get; private set; }
    public string? Ordinateur { get; private set; }
    public string? Motif { get; private set; }

    // Constructeur privé pour EF
    private HistoriqueAction() { }

    public static HistoriqueAction Creer(
        Guid? utilisateurId,
        string? nomUtilisateur,
        string action,
        string entite,
        string? entiteId,
        string? anciennesValeurs,
        string? nouvellesValeurs,
        DateTime utcNow,
        string? ordinateur = null,
        string? motif = null)
    {
        return new HistoriqueAction
        {
            UtilisateurId = utilisateurId,
            NomUtilisateur = nomUtilisateur,
            Action = action,
            Entite = entite,
            EntiteId = entiteId,
            AnciennesValeurs = anciennesValeurs,
            NouvellesValeurs = nouvellesValeurs,
            DateHeure = utcNow,
            Ordinateur = ordinateur,
            Motif = motif
        };
    }
}

