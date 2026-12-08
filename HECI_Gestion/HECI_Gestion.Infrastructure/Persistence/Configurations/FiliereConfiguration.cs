using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public class FiliereConfiguration : BaseEntityConfiguration<Filiere>
{
    public override void Configure(EntityTypeBuilder<Filiere> builder)
    {
        base.Configure(builder);

        builder.ToTable("Filieres");

        builder.Property(x => x.Code).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Libelle).IsRequired().HasMaxLength(100);
        builder.Property(x => x.EstActive).IsRequired();

        builder.HasOne(x => x.Pantheon)
               .WithMany()
               .HasForeignKey(x => x.PantheonId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.PantheonId, x.Code })
               .HasDatabaseName("IX_Filieres_Pantheon_Code")
               .HasFilter("IsDeleted = 0")
               .IsUnique();
    }
}
