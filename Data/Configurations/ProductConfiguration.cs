using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using IKAMark.Utils.Aggregations.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System;


namespace IKAMark.Utils.Aggregations.Data.Configurations;


internal class ProductConfiguration : IEntityTypeConfiguration<Product>
{

    public void Configure(EntityTypeBuilder<Product> builder)
    {

        // TODO: фактическое имя существующей таблицы в БД
        builder.ToTable("Products");

        builder.HasKey(p => p.Gtin);
        builder.Property(p => p.Gtin)
               .HasMaxLength(14)
               .IsRequired();

        // Строки 
        builder.Property(p => p.Name).HasMaxLength(256);
        builder.Property(p => p.DateExpInDays).HasMaxLength(16);
        builder.Property(p => p.Capacity).HasMaxLength(64);

        builder.Property(p => p.CertificateDocument).HasMaxLength(256);
        builder.Property(p => p.CertificateDocumentDate).HasMaxLength(32);
        builder.Property(p => p.CertificateDocumentNumber).HasMaxLength(64);

        builder.Property(p => p.TnvedCode).HasMaxLength(10);
        builder.Property(p => p.OwnerInn).HasMaxLength(12);
        builder.Property(p => p.ProducerInn).HasMaxLength(12);
        builder.Property(p => p.FactoryInn).HasMaxLength(12);

        builder.Property(p => p.TemplateName).HasMaxLength(256);

        // Скаляры  
        builder.Property(p => p.Data72);

        builder.Property(p => p.ExpirationIntervalInMin);
         
        builder.Property(p => p.RecipeId).HasDefaultValue(-1);
        builder.Property(p => p.ProductUsageType).HasDefaultValue(-1); 
        builder.Property(p => p.IsBlockedIntoTunover);
        builder.Property(p => p.IsInnerPack); 
        builder.Property(p => p.AggregationCodeType);

        // Перечисления
        builder.Property(p => p.DataMatrixType).HasConversion<int>();
        builder.Property(p => p.ProductGroupByAlias).HasConversion<int>();
         
        builder.Property(p => p.InnerGtins).HasColumnType("text[]");

        // Индексы
        builder.HasIndex(p => p.Name);
        builder.HasIndex(p => p.ProductGroupByAlias);
        builder.HasIndex(p => p.TnvedCode);
    }
}
