using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public class EtudiantConfiguration : BaseEntityConfiguration<Etudiant>
{
    public override void Configure(EntityTypeBuilder<Etudiant> builder)
    {
        base.Configure(builder);

        builder.ToTable("Etudiants");
        builder.Ignore(x => x.NomComplet);

        builder.Property(x => x.Matricule).IsRequired().HasMaxLength(30);
        builder.HasIndex(x => x.Matricule).IsUnique();

        builder.Property(x => x.Nom).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Prenoms).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Sexe).IsRequired().HasMaxLength(1);
        builder.Property(x => x.LieuNaissance).HasMaxLength(100);
        builder.Property(x => x.Nationalite).HasMaxLength(50);
        builder.Property(x => x.PhotoChemin).HasMaxLength(260);
        builder.Property(x => x.Telephone1).HasMaxLength(20);
        builder.Property(x => x.Telephone2).HasMaxLength(20);
        builder.Property(x => x.Email).HasMaxLength(150);
        builder.Property(x => x.Adresse).HasMaxLength(250);
        builder.Property(x => x.Ville).HasMaxLength(100);
        builder.Property(x => x.NomNormalise).IsRequired().HasMaxLength(100);
        builder.Property(x => x.PrenomsNormalise).IsRequired().HasMaxLength(150);

        builder.HasIndex(x => x.NomNormalise);
        builder.HasIndex(x => x.PrenomsNormalise);
        builder.HasIndex(x => x.Telephone1);
    }
}
