using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMealService.ConsoleApp.Migrations;

/// <inheritdoc />
[DbContext(typeof(DishRepository.DishesDbContext))]
[Migration("20260515110500_CreateDishes")]
public partial class CreateDishes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "dishes",
            columns: table => new
            {
                article = table.Column<string>(type: "text", nullable: false),
                id = table.Column<string>(type: "text", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                price = table.Column<decimal>(type: "numeric(18, 2)", nullable: false),
                is_weighted = table.Column<bool>(type: "boolean", nullable: false),
                full_path = table.Column<string>(type: "text", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_dishes", x => x.article);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "dishes");
    }
}
