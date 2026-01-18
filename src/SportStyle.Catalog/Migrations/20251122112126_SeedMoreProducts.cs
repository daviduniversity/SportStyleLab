using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SportStyle.Catalog.Migrations
{
    /// <inheritdoc />
    public partial class SeedMoreProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: new Guid("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
                columns: new[] { "Description", "Name", "Price", "StockQuantity" },
                values: new object[] { "Зручна футболка", "Nike Air T-Shirt", 500m, 100 });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "BrandId", "Description", "Name", "Price", "StockQuantity" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), 1, "Кросівки для бігу", "Nike Air Max Sneakers", 4500m, 20 },
                    { new Guid("22222222-2222-2222-2222-222222222222"), 2, "Шорти для тренувань", "Adidas Running Shorts", 1200m, 50 },
                    { new Guid("33333333-3333-3333-3333-333333333333"), 2, "Кепка літня", "Adidas Cap", 600m, 30 },
                    { new Guid("44444444-4444-4444-4444-444444444444"), 1, "Теплий костюм", "Nike Pro Tech Fleece", 6000m, 10 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: new Guid("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
                columns: new[] { "Description", "Name", "Price", "StockQuantity" },
                values: new object[] { null, "Test Product Seed", 100m, 10 });
        }
    }
}
