using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Domain.EntitiesConfigurations
{
    public class ProductEntityConfiguration : BaseEntityConfiguration<Product>
    {
        public override void EntityConfiguration(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable($"M_{nameof(Product)}", table =>
                table.HasCheckConstraint("CK_M_Product_StockQuantity", "[StockQuantity] >= 0"));

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.StockQuantity).IsRequired();

            builder.Property(p => p.Price)
                .IsRequired()
                .HasColumnType("decimal(18,2)");
        }
    }
}
