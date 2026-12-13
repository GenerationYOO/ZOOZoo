using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Domain.Entities;

namespace ZOOZoo.Infrastructure.Configurations
{
    public class FoodConfiguration : IEntityTypeConfiguration<Food>
    {
        public void Configure(EntityTypeBuilder<Food> builder)
        {
            builder.ToTable("Foods");

            builder.HasKey(f => f.Id);

            builder.Property(f => f.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(f => f.Description)
                .HasMaxLength(500);

            builder.Property(f => f.FoodCategory)
                .IsRequired();

            builder.Property(f => f.FoodUnit)
                .IsRequired();

            builder.Property(f => f.IsAvailable)
                .IsRequired();

            builder.Property(f => f.Vitamins)
                .HasField("vitamins")
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .IsRequired();
        }
    }
}