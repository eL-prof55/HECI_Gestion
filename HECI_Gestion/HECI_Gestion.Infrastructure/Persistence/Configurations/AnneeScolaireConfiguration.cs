using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public class AnneeScolaireConfiguration : BaseEntityConfiguration<AnneeScolaire>
{
    public override void Configure(EntityTypeBuilder<AnneeScolaire> builder)
    {
        base.Configure(builder);

        builder.ToTable("AnneesScolaires");
        builder.Ignore(x => x.EstModifiable);

        builder.Property(x => x.Libelle).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.Libelle).IsUnique();

        builder.Property(x => x.DateDebut).IsRequired();
        builder.Property(x => x.DateFin).IsRequired();
        builder.Property(x => x.Statut).IsRequired().HasConversion<int>();
        builder.Property(x => x.EstVerrouillee).IsRequired();

        // Une seule année active à la fois (même filtre que IX_AnneesScolaires_Active en SQL)
        builder.HasIndex(x => x.Statut)
               .HasDatabaseName("IX_AnneesScolaires_Active")
               .HasFilter("Statut = 1 AND IsDeleted = 0")
               .IsUnique();
    }
}
