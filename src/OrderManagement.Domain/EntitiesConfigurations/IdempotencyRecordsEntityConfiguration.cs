using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Domain.EntitiesConfigurations
{
    public class IdempotencyRecordsEntityConfiguration : BaseEntityConfiguration<IdempotencyRecords>
    {
        public override void EntityConfiguration(EntityTypeBuilder<IdempotencyRecords> builder)
        {
            builder.ToTable($"H_{nameof(IdempotencyRecords)}");
            builder.HasKey(x => new { x.Endpoint, x.Key });
            builder.Property(x => x.Key).HasMaxLength(128);
            builder.Property(x => x.Endpoint).HasMaxLength(200);
        }
    }
}
