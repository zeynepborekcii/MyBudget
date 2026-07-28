using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyBudget.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedSystemCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "ColorHex", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "DisplayOrder", "IconCode", "IsArchived", "IsDefault", "IsDeleted", "Name", "Type", "UpdatedAt", "UpdatedBy", "UserId" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), "#4CAF50", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 1, "salary", false, true, false, "Maaş", "Income", null, null, null },
                    { new Guid("10000000-0000-0000-0000-000000000002"), "#8BC34A", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 2, "scholarship", false, true, false, "Burs", "Income", null, null, null },
                    { new Guid("10000000-0000-0000-0000-000000000003"), "#CDDC39", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 3, "extra", false, true, false, "Ek Gelir", "Income", null, null, null },
                    { new Guid("10000000-0000-0000-0000-000000000004"), "#FFEB3B", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 4, "gift", false, true, false, "Hediye", "Income", null, null, null },
                    { new Guid("10000000-0000-0000-0000-000000000005"), "#FFC107", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 5, "interest", false, true, false, "Faiz", "Income", null, null, null },
                    { new Guid("10000000-0000-0000-0000-000000000006"), "#9E9E9E", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 6, "other_income", false, true, false, "Diğer", "Income", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000001"), "#F44336", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 1, "grocery", false, true, false, "Market", "Expense", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000002"), "#E91E63", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 2, "transport", false, true, false, "Ulaşım", "Expense", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000003"), "#9C27B0", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 3, "restaurant", false, true, false, "Yemek", "Expense", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000004"), "#795548", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 4, "coffee", false, true, false, "Kahve", "Expense", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000005"), "#673AB7", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 5, "receipt", false, true, false, "Fatura", "Expense", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000006"), "#3F51B5", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 6, "home", false, true, false, "Kira", "Expense", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000007"), "#2196F3", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 7, "health", false, true, false, "Sağlık", "Expense", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000008"), "#03A9F4", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 8, "education", false, true, false, "Eğitim", "Expense", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000009"), "#00BCD4", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 9, "clothing", false, true, false, "Giyim", "Expense", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000010"), "#009688", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 10, "entertainment", false, true, false, "Eğlence", "Expense", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000011"), "#607D8B", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 11, "technology", false, true, false, "Teknoloji", "Expense", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000012"), "#FF9800", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 12, "subscription", false, true, false, "Abonelik", "Expense", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000013"), "#FF5722", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 13, "house", false, true, false, "Ev", "Expense", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000014"), "#3E2723", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 14, "flight", false, true, false, "Seyahat", "Expense", null, null, null },
                    { new Guid("20000000-0000-0000-0000-000000000015"), "#9E9E9E", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, null, 15, "other_expense", false, true, false, "Diğer", "Expense", null, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000012"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000013"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000014"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000015"));
        }
    }
}
