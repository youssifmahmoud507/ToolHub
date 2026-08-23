using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Domain.Entities;

namespace ToolHub.Infrastructure.Data.Configrations
{
    internal class EquipmentConfigurations : IEntityTypeConfiguration<Equipment>
    {
        public void Configure(EntityTypeBuilder<Equipment> builder)
        {
            builder.ToTable("Equipments");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(150);
            builder.Property(x => x.SerialNumber).HasMaxLength(100);
            builder.Property(x => x.DailyRate).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.IsAvailable).IsRequired().HasDefaultValue(true);
            builder.HasOne(x => x.Category).WithMany(x => x.Equipments).HasForeignKey(x => x.CategoryId);
            builder.HasMany(x => x.Rentals).WithOne(x => x.Equipment).HasForeignKey(x => x.EquipmentId);
            builder.HasIndex(x => x.SerialNumber).IsUnique().HasFilter("[SerialNumber] IS NOT NULL");
        }
    }
}
