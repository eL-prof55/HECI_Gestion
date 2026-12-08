using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Repositories;

/// <summary>
/// Met à jour uniquement les colonnes de l'entité elle-même.
/// Avant, DbSet.Update() réécrivait aussi toutes les entités liées chargées par Include
/// (Panthéon d'une filière, étudiant d'une inscription...), avec des valeurs parfois périmées.
///
/// Concurrence optimiste : la version lue par le service sert de condition dans le UPDATE.
/// Si quelqu'un a modifié la ligne entre-temps, EF lève DbUpdateConcurrencyException
/// au lieu d'écraser silencieusement sa modification.
/// </summary>
internal static class MiseAJourEntite
{
    public static async Task CopierValeursDansEntiteSuivieAsync<TEntite>(
        HeciDbContext context, TEntite entiteModifiee, CancellationToken cancellationToken)
        where TEntite : BaseEntity
    {
        var entiteEnBase = await context.Set<TEntite>()
            .FirstOrDefaultAsync(entite => entite.Id == entiteModifiee.Id, cancellationToken)
            ?? throw new InvalidOperationException("L'élément à modifier n'existe plus en base.");

        var entree = context.Entry(entiteEnBase);
        entree.CurrentValues.SetValues(entiteModifiee);

        var version = entree.Property(entite => entite.RowVersion);
        version.OriginalValue = entiteModifiee.RowVersion;
        version.CurrentValue = Guid.NewGuid().ToByteArray();
    }

    public static async Task MettreAJourAsync<TEntite>(
        HeciDbContext context, TEntite entiteModifiee, CancellationToken cancellationToken)
        where TEntite : BaseEntity
    {
        await CopierValeursDansEntiteSuivieAsync(context, entiteModifiee, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}
