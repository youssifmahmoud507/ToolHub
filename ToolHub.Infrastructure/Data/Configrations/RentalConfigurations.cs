using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Enums;

namespace ToolHub.Infrastructure.Data.Configrations
{
    internal class RentalConfigurations : IEntityTypeConfiguration<Rental>
    {
        public void Configure(EntityTypeBuilder<Rental> builder)
        {
            builder.ToTable("Rentals");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.RentalDate).IsRequired();
            builder.Property(x => x.DueDate).IsRequired();
            builder.Property(x => x.ReturnDate).IsRequired(false);
            builder.Property(x => x.Status).IsRequired().HasDefaultValue(RentalStatus.Active);
            builder.Property(x => x.TotalCost).IsRequired(false).HasColumnType("decimal(18,2)");
            builder.HasOne(x => x.Customer).WithMany(x => x.Rentals).HasForeignKey(x => x.CustomerId);
            builder.HasOne(x => x.Equipment).WithMany(x => x.Rentals).HasForeignKey(x => x.EquipmentId);
        }
    }
}
