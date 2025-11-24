using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Colour",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(5780), new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(5797), "Black", "System" },
                    { 2, "System", new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(5799), new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(5800), "Blue", "System" }
                });

            migrationBuilder.InsertData(
                table: "Make",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(6030), new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(6031), "BMW", "System" },
                    { 2, "System", new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(6033), new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(6034), "Toyota", "System" }
                });

            migrationBuilder.InsertData(
                table: "Model",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(6114), new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(6115), "i4", "System" },
                    { 2, "System", new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(6117), new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(6117), "X5", "System" },
                    { 3, "System", new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(6119), new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(6120), "Prius", "System" },
                    { 4, "System", new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(6121), new DateTime(2025, 11, 24, 11, 44, 15, 316, DateTimeKind.Local).AddTicks(6122), "C-HR", "System" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
