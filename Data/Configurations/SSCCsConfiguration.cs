using IKAMark.Utils.Aggregations.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKAMark.Utils.Aggregations.Data.Configurations;

internal class SSCCsConfiguration : IEntityTypeConfiguration<SSCC>
{
    public void Configure(EntityTypeBuilder<SSCC> builder)
    {
        builder.ToTable("SSCCs");
        builder.HasKey(a => a.Code);
        builder.Property(a => a.Code).ValueGeneratedNever();

        //  только фиксация того, что уже в БД
        builder.Property(p => p.Code).HasMaxLength(256);
        builder.Property(p => p.PartyId).HasMaxLength(512); 
        builder.Property(p => p.Status).HasConversion<int>();
        builder.Property(p => p.Type).HasConversion<int>(); 
        builder.HasIndex(p => p.Status);
    }
}
