using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public class SemestreConfiguration : BaseEntityConfiguration<Semestre>
{
    public override void Configure(EntityTypeBuilder<Semestre> builder)
    {
        base.Configure(builder);

        builder.ToTable("Semestres");

        builder.Property(x => x.Numero).IsRequired();
        builder.Property(x => x.Libelle).IsRequired().HasMaxLength(50);
        builder.Property(x => x.EstVerrouille).IsRequired();

        // Aligné sur le script SQL : pas de suppression en cascade
        builder.HasOne(x => x.AnneeScolaire)
               .WithMany()
               .HasForeignKey(x => x.AnneeScolaireId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.AnneeScolaireId, x.Numero })
               .HasDatabaseName("IX_Semestres_Annee_Numero")
               .HasFilter("IsDeleted = 0")
               .IsUnique();
    }
}
