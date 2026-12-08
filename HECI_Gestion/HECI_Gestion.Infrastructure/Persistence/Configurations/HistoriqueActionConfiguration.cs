using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public class HistoriqueActionConfiguration : IEntityTypeConfiguration<HistoriqueAction>
{
    public void Configure(EntityTypeBuilder<HistoriqueAction> builder)
    {
        builder.ToTable("HistoriqueActions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Action)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(x => x.Entite)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(x => x.EntiteId)
               .HasMaxLength(50);

        builder.Property(x => x.NomUtilisateur)
               .HasMaxLength(100);

        builder.Property(x => x.Ordinateur)
               .HasMaxLength(100);

        builder.Property(x => x.Motif)
               .HasMaxLength(500);

        builder.Property(x => x.AnciennesValeurs)
               .HasColumnType("TEXT");

        builder.Property(x => x.NouvellesValeurs)
               .HasColumnType("TEXT");

        builder.Property(x => x.DateHeure)
               .IsRequired();

        // Index pour les recherches fréquentes
        builder.HasIndex(x => x.DateHeure);
        builder.HasIndex(x => x.UtilisateurId);
        builder.HasIndex(x => new { x.Entite, x.EntiteId });
    }
}

