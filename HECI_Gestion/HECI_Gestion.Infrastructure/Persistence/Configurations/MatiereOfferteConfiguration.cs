using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public class MatiereOfferteConfiguration : BaseEntityConfiguration<MatiereOfferte>
{
    public override void Configure(EntityTypeBuilder<MatiereOfferte> builder)
    {
        base.Configure(builder);

        builder.ToTable("MatieresOffertes");

        builder.Property(x => x.Coefficient).IsRequired();
        builder.Property(x => x.VolumeHoraire).IsRequired();

        builder.HasOne(x => x.AnneeScolaire).WithMany().HasForeignKey(x => x.AnneeScolaireId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Filiere).WithMany().HasForeignKey(x => x.FiliereId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Niveau).WithMany().HasForeignKey(x => x.NiveauId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Matiere).WithMany().HasForeignKey(x => x.MatiereId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.AnneeScolaireId, x.FiliereId, x.NiveauId, x.MatiereId })
               .HasDatabaseName("IX_MatieresOffertes_Unique")
               .HasFilter("IsDeleted = 0")
               .IsUnique();
    }
}
