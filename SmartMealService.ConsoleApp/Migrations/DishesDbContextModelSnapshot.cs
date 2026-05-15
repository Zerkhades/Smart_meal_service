using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace SmartMealService.ConsoleApp.Migrations;

[DbContext(typeof(DishRepository.DishesDbContext))]
partial class DishesDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.11")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        modelBuilder.Entity("SmartMealService.ConsoleApp.DishRepository+DishEntity", entity =>
        {
            entity.Property<string>("Article")
                .HasColumnType("text")
                .HasColumnName("article");

            entity.Property<string>("FullPath")
                .IsRequired()
                .HasColumnType("text")
                .HasColumnName("full_path");

            entity.Property<string>("Id")
                .IsRequired()
                .HasColumnType("text")
                .HasColumnName("id");

            entity.Property<bool>("IsWeighted")
                .HasColumnType("boolean")
                .HasColumnName("is_weighted");

            entity.Property<string>("Name")
                .IsRequired()
                .HasColumnType("text")
                .HasColumnName("name");

            entity.Property<decimal>("Price")
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("price");

            entity.Property<DateTimeOffset>("UpdatedAt")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("updated_at");

            entity.HasKey("Article");

            entity.ToTable("dishes");
        });
    }
}
