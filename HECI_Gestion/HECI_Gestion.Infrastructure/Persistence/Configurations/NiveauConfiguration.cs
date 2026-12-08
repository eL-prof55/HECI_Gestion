using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public class NiveauConfiguration : BaseEntityConfiguration<Niveau>
{
    public override void Configure(EntityTypeBuilder<Niveau> builder)
    {
        base.Configure(builder);

        builder.ToTable("Niveaux");

        builder.Property(x => x.Ordre).IsRequired();
        builder.HasIndex(x => x.Ordre).IsUnique();
        builder.Property(x => x.Libelle).IsRequired().HasMaxLength(50);
        builder.Property(x => x.EstActif).IsRequired();
    }
}
