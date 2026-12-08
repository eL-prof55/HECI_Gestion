using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Configurations;

public class PantheonConfiguration : BaseEntityConfiguration<Pantheon>
{
    public override void Configure(EntityTypeBuilder<Pantheon> builder)
    {
        base.Configure(builder);

        builder.ToTable("Pantheons");

        builder.Property(x => x.Code)
               .IsRequired()
               .HasMaxLength(10);

        builder.HasIndex(x => x.Code)
               .IsUnique();

        builder.Property(x => x.Libelle)
               .IsRequired()
               .HasMaxLength(50);
    }
}