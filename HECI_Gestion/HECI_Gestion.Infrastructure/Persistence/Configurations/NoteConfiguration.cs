using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public class NoteConfiguration : BaseEntityConfiguration<Note>
{
    public override void Configure(EntityTypeBuilder<Note> builder)
    {
        base.Configure(builder);

        builder.ToTable("Notes");

        builder.Property(x => x.NoteSur20);
        builder.Property(x => x.EstAbsent).IsRequired();
        builder.Property(x => x.Appreciation).HasMaxLength(200);

        builder.HasOne(x => x.Inscription).WithMany().HasForeignKey(x => x.InscriptionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.MatiereOfferte).WithMany().HasForeignKey(x => x.MatiereOfferteId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Semestre).WithMany().HasForeignKey(x => x.SemestreId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.InscriptionId, x.MatiereOfferteId, x.SemestreId })
               .HasDatabaseName("IX_Notes_Unique")
               .HasFilter("IsDeleted = 0")
               .IsUnique();
    }
}
