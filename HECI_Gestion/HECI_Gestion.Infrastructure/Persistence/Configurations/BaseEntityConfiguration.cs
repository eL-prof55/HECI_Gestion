using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.CreatedAt).IsRequired();
        builder.Property(e => e.CreatedBy);
        builder.Property(e => e.UpdatedAt);
        builder.Property(e => e.UpdatedBy);

        // Les valeurs par défaut sont dans le SQL : pas de HasDefaultValue côté EF,
        // sinon EF n'envoie pas la valeur "false" et la base applique son défaut.
        builder.Property(e => e.IsDeleted).IsRequired();
        builder.Property(e => e.DeletedAt);
        builder.Property(e => e.DeletedBy);

        // Le nom de colonne des scripts SQL est "DeleteReason".
        builder.Property(e => e.DeletedReason)
               .HasColumnName("DeleteReason")
               .HasMaxLength(500);

        // SQLite ne sait pas générer de rowversion : la version est un jeton géré par l'application
        // (nouvelle valeur à chaque mise à jour, voir Repositories/MiseAJourEntite).
        builder.Property(e => e.RowVersion).IsConcurrencyToken();

        builder.HasIndex(e => e.IsDeleted);
    }
}
