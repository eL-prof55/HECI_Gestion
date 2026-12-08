using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public class UtilisateurConfiguration : BaseEntityConfiguration<Utilisateur>
{
    public override void Configure(EntityTypeBuilder<Utilisateur> builder)
    {
        base.Configure(builder);

        builder.ToTable("Utilisateurs");

        builder.Property(x => x.NomUtilisateur).IsRequired().HasMaxLength(50);
        builder.HasIndex(x => x.NomUtilisateur).IsUnique();
        builder.Property(x => x.MotDePasseHash).IsRequired().HasMaxLength(200);
        builder.Property(x => x.NomComplet).IsRequired().HasMaxLength(150);

        // Stocké en texte ("Admin" / "Secretaire") comme avant
        builder.Property(x => x.Role).IsRequired().HasMaxLength(30).HasConversion<string>();

        builder.Property(x => x.EstActif).IsRequired();

        // Colonnes ajoutées par 0008_Securite_Utilisateurs_Et_Audit.sql
        builder.Property(x => x.DoitChangerMotDePasse).IsRequired();
        builder.Property(x => x.NombreEchecsConnexion).IsRequired();
        builder.Property(x => x.VerrouilleJusqua);
    }
}
