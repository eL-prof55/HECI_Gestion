using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public class MatiereConfiguration : BaseEntityConfiguration<Matiere>
{
    public override void Configure(EntityTypeBuilder<Matiere> builder)
    {
        base.Configure(builder);

        builder.ToTable("Matieres");

        builder.Property(x => x.Code).IsRequired().HasMaxLength(20);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.Property(x => x.Libelle).IsRequired().HasMaxLength(150);
        builder.Property(x => x.EstActive).IsRequired();
    }
}
