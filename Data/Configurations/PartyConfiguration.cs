using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IKAMark.Utils.Aggregations.Models;
using Microsoft.EntityFrameworkCore;


namespace IKAMark.Utils.Aggregations.Data.Configurations;


public class PartyConfiguration : IEntityTypeConfiguration<Party>
{
    public void Configure(EntityTypeBuilder<Party> builder)
    {
        // TODO: фактическое имя существующей таблицы в БД
        builder.ToTable("Parties");

        builder.HasKey(p => p.Id); 
        builder.Property(p => p.Id).ValueGeneratedOnAdd();
          
        //  только фиксация того, что уже в БД
        builder.Property(p => p.Name).HasMaxLength(256);
        builder.Property(p => p.FileName).HasMaxLength(512);
        builder.Property(p => p.Gtin).HasMaxLength(14);
        builder.Property(p => p.GroupCodeForAnalizes).HasMaxLength(128);
        builder.Property(p => p.AggregationCisesType).HasMaxLength(64);
        builder.Property(p => p.ParentParty).HasMaxLength(64);
        builder.Property(p => p.OrderId).HasMaxLength(64);
        builder.Property(p => p.StatusReason).HasMaxLength(512);
        builder.Property(p => p.TradeNumber).HasMaxLength(64);
        builder.Property(p => p.VeterinaryAccompanyingDocument).HasMaxLength(128);
         
        builder.Property(p => p.PartyType).HasConversion<int>();
        builder.Property(p => p.Reserved).HasConversion<int>();
        builder.Property(p => p.Status).HasConversion<int>();
        builder.Property(p => p.SSCC_Binding).HasConversion<int>();

        builder.HasIndex(p => p.Name);
        builder.HasIndex(p => p.Status);
    }
}
