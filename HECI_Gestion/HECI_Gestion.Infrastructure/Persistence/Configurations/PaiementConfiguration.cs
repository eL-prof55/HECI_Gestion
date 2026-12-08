using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public class PaiementConfiguration : BaseEntityConfiguration<Paiement>
{
    public override void Configure(EntityTypeBuilder<Paiement> builder)
    {
        base.Configure(builder);

        builder.ToTable("Paiements");
        builder.Ignore(x => x.EstValide);

        builder.Property(x => x.Montant).IsRequired();
        builder.Property(x => x.DatePaiement).IsRequired();

        // Stocké en texte ("Valide" / "Annule") comme avant
        builder.Property(x => x.Statut).IsRequired().HasMaxLength(20).HasConversion<string>();

        builder.Property(x => x.Reference).HasMaxLength(50);
        builder.Property(x => x.Commentaire).HasMaxLength(250);
        builder.Property(x => x.MotifAnnulation).HasMaxLength(250);

        builder.HasOne(x => x.Inscription)
               .WithMany()
               .HasForeignKey(x => x.InscriptionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.InscriptionId);
        builder.HasIndex(x => x.DatePaiement);
    }
}
