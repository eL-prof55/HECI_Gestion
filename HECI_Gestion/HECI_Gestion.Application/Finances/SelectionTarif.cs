using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Finances;

/// <summary>
/// Règle de priorité des tarifs, appliquée sur une liste déjà chargée :
/// tarif de la filière, puis du Panthéon, puis tarif général du niveau (le plus récent en cas d'égalité).
/// </summary>
public static class SelectionTarif
{
    public static TarifScolarite? Trouver(IEnumerable<TarifScolarite> tarifsDeLAnnee, Guid niveauId, Guid? filiereId, Guid? pantheonId)
    {
        var tarifsDuNiveau = tarifsDeLAnnee
            .Where(tarif => tarif.NiveauId == niveauId && !tarif.IsDeleted)
            .OrderByDescending(tarif => tarif.CreatedAt)
            .ToList();

        return (filiereId.HasValue ? tarifsDuNiveau.FirstOrDefault(tarif => tarif.FiliereId == filiereId) : null)
               ?? (pantheonId.HasValue ? tarifsDuNiveau.FirstOrDefault(tarif => tarif.PantheonId == pantheonId && tarif.FiliereId == null) : null)
               ?? tarifsDuNiveau.FirstOrDefault(tarif => tarif.FiliereId == null && tarif.PantheonId == null);
    }
}
