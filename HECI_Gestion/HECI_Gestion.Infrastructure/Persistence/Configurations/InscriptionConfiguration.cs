using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public class InscriptionConfiguration : BaseEntityConfiguration<Inscription>
{
    public override void Configure(EntityTypeBuilder<Inscription> builder)
    {
        base.Configure(builder);

        builder.ToTable("Inscriptions");
        builder.Ignore(x => x.EstAnnulee);

        builder.Property(x => x.DateInscription).IsRequired();
        builder.Property(x => x.Statut).IsRequired().HasConversion<int>();

        // Stocké en texte ("Nouvelle" / "Reinscription") comme avant
        builder.Property(x => x.Type).IsRequired().HasMaxLength(20).HasConversion<string>();

        builder.HasOne(x => x.Etudiant).WithMany().HasForeignKey(x => x.EtudiantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.AnneeScolaire).WithMany().HasForeignKey(x => x.AnneeScolaireId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Filiere).WithMany().HasForeignKey(x => x.FiliereId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Niveau).WithMany().HasForeignKey(x => x.NiveauId).OnDelete(DeleteBehavior.Restrict);

        // Une seule inscription non annulée par étudiant et par année
        builder.HasIndex(x => new { x.EtudiantId, x.AnneeScolaireId })
               .HasDatabaseName("IX_Inscriptions_Etudiant_Annee")
               .IsUnique()
               .HasFilter("IsDeleted = 0 AND Statut != 4");
    }
}
