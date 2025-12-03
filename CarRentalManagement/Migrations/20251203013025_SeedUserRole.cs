using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedUserRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "ad2bcf0c-20db-474f-8407-5a6b159518ba", null, "Administrator", "ADMINISTRATOR" },
                    { "bd2bcf0c-20db-474f-8407-5a6b159518bb", null, "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "3781efa7-66dc-47f0-860f-e506d04102e4", 0, "4525590d-c91c-4662-8a20-91f74528277a", "admin@localhost.com", true, "Admin", "User", false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAEKjdwNekHIR3tdGyBuHzb/OtwNdCWrhyvFoP97j0XSzsziiR+3jOIujL3l6gYLSP9g==", null, false, "8ef5d408-81c7-4cda-9a30-53d8186bd258", false, "admin@localhost.com" });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(1051), new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(1086) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(1091), new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(1093) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(1725), new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(1727) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(1730), new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(1732) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(2013), new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(2014) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(2017), new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(2018) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(2021), new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(2022) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(2025), new DateTime(2025, 12, 3, 9, 30, 20, 444, DateTimeKind.Local).AddTicks(2026) });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "bd2bcf0c-20db-474f-8407-5a6b159518bb");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ad2bcf0c-20db-474f-8407-5a6b159518ba");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3781efa7-66dc-47f0-860f-e506d04102e4");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8166), new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8185) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8187), new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8188) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8398), new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8398) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8400), new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8401) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8503), new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8503) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8505), new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8506) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8507), new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8508) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8509), new DateTime(2025, 12, 3, 9, 22, 7, 158, DateTimeKind.Local).AddTicks(8510) });
        }
    }
}
