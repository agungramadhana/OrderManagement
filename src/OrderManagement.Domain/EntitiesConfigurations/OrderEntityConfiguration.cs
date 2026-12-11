using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Domain.EntitiesConfigurations
{
    public class OrderEntityConfiguration : BaseEntityConfiguration<Order>
    {
        public override void EntityConfiguration(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable($"T_{nameof(Order)}");

            builder.Property(x => x.ShippingAddress)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.TotalAmount).IsRequired();
        }
    }
}
