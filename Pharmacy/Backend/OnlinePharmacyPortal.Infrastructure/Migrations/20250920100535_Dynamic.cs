using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlinePharmacyPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Dynamic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AuditLogs",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Medicines",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AuditLogs",
                columns: new[] { "Id", "Action", "ChangedBy", "CreatedDate", "IsDeleted", "NewValues", "OldValues", "TableName" },
                values: new object[] { 1, "InitialSeed", "System", new DateTime(2025, 9, 20, 9, 51, 37, 473, DateTimeKind.Utc).AddTicks(6102), false, "Categories, Medicines, Users", null, "Seed" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 9, 20, 9, 51, 37, 472, DateTimeKind.Utc).AddTicks(7728));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 9, 20, 9, 51, 37, 472, DateTimeKind.Utc).AddTicks(7998));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 9, 20, 9, 51, 37, 472, DateTimeKind.Utc).AddTicks(8106));

            migrationBuilder.InsertData(
                table: "Medicines",
                columns: new[] { "Id", "CategoryId", "CreatedDate", "Description", "ExpiryDate", "ImageUrl", "IsDeleted", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 9, 20, 9, 51, 37, 473, DateTimeKind.Utc).AddTicks(3967), "Soothing gel for skin", new DateTime(2027, 9, 20, 9, 51, 37, 473, DateTimeKind.Utc).AddTicks(3306), null, false, "Aloe Vera Gel", 250m },
                    { 2, 2, new DateTime(2025, 9, 20, 9, 51, 37, 473, DateTimeKind.Utc).AddTicks(3976), "Immunity booster", new DateTime(2027, 9, 20, 9, 51, 37, 473, DateTimeKind.Utc).AddTicks(3971), null, false, "Vitamin C 500mg", 120m },
                    { 3, 3, new DateTime(2025, 9, 20, 9, 51, 37, 473, DateTimeKind.Utc).AddTicks(3979), "Pain & fever relief", new DateTime(2026, 9, 20, 9, 51, 37, 473, DateTimeKind.Utc).AddTicks(3978), null, false, "Paracetamol 500mg", 40m }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedDate", "Email", "IsDeleted", "Name", "PasswordHash", "Phone", "ProfileImageUrl", "Role" },
                values: new object[] { 1, new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@pharmacy.com", false, "Admin", "pEY1AgAWxDxIbbO+kCJRYQ==.rrl3N+bXmQX3hj2zuxo4SrZZ6gHnylHkvYwPzDJrgaA=", null, null, 0 });
        }
    }
}
