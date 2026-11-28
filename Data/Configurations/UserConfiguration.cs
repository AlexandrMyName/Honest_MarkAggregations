using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IKAMark.Utils.Aggregations.Models;
using Microsoft.EntityFrameworkCore;


namespace IKAMark.Utils.Aggregations.Data.Configurations;


public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.RefId);
        builder.Property(u => u.RefId).HasColumnName("Id");   // реальное имя PK-колонки

        builder.Property(u => u.Role)
               .HasColumnName("Role")
               .HasConversion<byte>();

        builder.Property(u => u.Name).HasColumnName("Name").HasMaxLength(128);
        builder.Property(u => u.Surname).HasColumnName("Surname").HasMaxLength(128);
        builder.Property(u => u.Patronymic).HasColumnName("Patronymic").HasMaxLength(128);
        builder.Property(u => u.Login).HasColumnName("Login").HasMaxLength(128);
        builder.Property(u => u.Password).HasColumnName("Password").HasMaxLength(128);
        builder.Property(u => u.Reservation)
               .HasColumnName("Reservation")
               .HasConversion<sbyte>();

        builder.HasIndex(u => u.Login).IsUnique();
    }
}