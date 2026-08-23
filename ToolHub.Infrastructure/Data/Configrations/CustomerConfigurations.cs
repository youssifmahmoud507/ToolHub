using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Domain.Entities;

namespace ToolHub.Infrastructure.Data.Configrations
{
    internal class CustomerConfigurations : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");
            builder.HasKey(x => x.Id);
            builder.Property(x =>x.FullName).IsRequired().HasMaxLength(150);
            builder.Property(x => x.Email).IsRequired().HasMaxLength(250);
            builder.Property( x=>x.PhoneNumber).HasMaxLength(20);
            builder.Property(x => x.Address).HasMaxLength(300);
            builder.HasMany(x => x.Rentals).WithOne(x => x.Customer).HasForeignKey(x => x.CustomerId);
            builder.HasIndex(x => x.Email).IsUnique();
        }
    }
}
