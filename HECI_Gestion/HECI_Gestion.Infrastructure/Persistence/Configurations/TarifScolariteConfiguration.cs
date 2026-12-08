using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public class TarifScolariteConfiguration : BaseEntityConfiguration<TarifScolarite>
{
    public override void Configure(EntityTypeBuilder<TarifScolarite> builder)
    {
        base.Configure(builder);

        builder.ToTable("TarifsScolarite");

        builder.Property(x => x.Montant).IsRequired();

        builder.HasOne(x => x.AnneeScolaire)
               .WithMany()
               .HasForeignKey(x => x.AnneeScolaireId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Pantheon)
               .WithMany()
               .HasForeignKey(x => x.PantheonId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Filiere)
               .WithMany()
               .HasForeignKey(x => x.FiliereId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Niveau)
               .WithMany()
               .HasForeignKey(x => x.NiveauId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}