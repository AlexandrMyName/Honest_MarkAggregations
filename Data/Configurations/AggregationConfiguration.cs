using IKAMark.Utils.Aggregations.Models.Aggregations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IKAMark.Utils.Aggregations.Data;

/// <summary>
/// Маппинг Aggregation на существующую таблицу "Aggregations".
/// Схемой управляет другой проект - здесь только соответствие, без миграций.
/// </summary>
public sealed class AggregationConfiguration : IEntityTypeConfiguration<Aggregation>
{ 

    public void Configure(EntityTypeBuilder<Aggregation> builder)
    {

        builder.ToTable("Aggregations");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.Code)
            .HasColumnType("text")
            .IsRequired();

        builder.Property(a => a.DateTimeCreate)
            .HasColumnType("timestamp without time zone");

        builder.Property(a => a.ExternalCode)
            .HasColumnType("text");
         
        builder.Property(a => a.InternalCodes)
            .HasColumnType("text[]");

        builder.Property(a => a.VeterinaryAccompanyingDocument)
            .HasMaxLength(50);

        builder.Property(a => a.PartyId)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(a => a.Reason)
            .HasColumnType("text");
    }
}
