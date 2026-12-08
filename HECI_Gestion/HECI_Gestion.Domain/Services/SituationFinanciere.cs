namespace HECI_Gestion.Domain.Services;

public enum StatutFinancier
{
    NonPaye,
    Partiel,
    Complet,
    TarifNonDefini
}

/// <summary>
/// Calculs du cahier des charges (§15) :
/// reste à payer = attendu - payé (minimum 0) ; trop-perçu = payé - attendu (minimum 0).
/// </summary>
public sealed record SituationFinanciere(int? MontantAttendu, int MontantPaye)
{
    public int ResteAPayer => MontantAttendu.HasValue ? Math.Max(0, MontantAttendu.Value - MontantPaye) : 0;

    public int TropPercu => MontantAttendu.HasValue ? Math.Max(0, MontantPaye - MontantAttendu.Value) : 0;

    public StatutFinancier Statut
    {
        get
        {
            if (!MontantAttendu.HasValue)
                return StatutFinancier.TarifNonDefini;
            if (MontantPaye >= MontantAttendu.Value)
                return StatutFinancier.Complet;
            return MontantPaye == 0 ? StatutFinancier.NonPaye : StatutFinancier.Partiel;
        }
    }

    public string LibelleStatut => Statut switch
    {
        StatutFinancier.NonPaye => "Non payé",
        StatutFinancier.Partiel => "Partiel",
        StatutFinancier.Complet => "Complet",
        _ => "Tarif non défini"
    };
}
