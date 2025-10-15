using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlinePharmacyPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedStaticData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AuditLogs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 9, 20, 9, 51, 37, 473, DateTimeKind.Utc).AddTicks(6102));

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

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "ExpiryDate" },
                values: new object[] { new DateTime(2025, 9, 20, 9, 51, 37, 473, DateTimeKind.Utc).AddTicks(3967), new DateTime(2027, 9, 20, 9, 51, 37, 473, DateTimeKind.Utc).AddTicks(3306) });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "ExpiryDate" },
                values: new object[] { new DateTime(2025, 9, 20, 9, 51, 37, 473, DateTimeKind.Utc).AddTicks(3976), new DateTime(2027, 9, 20, 9, 51, 37, 473, DateTimeKind.Utc).AddTicks(3971) });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "ExpiryDate" },
                values: new object[] { new DateTime(2025, 9, 20, 9, 51, 37, 473, DateTimeKind.Utc).AddTicks(3979), new DateTime(2026, 9, 20, 9, 51, 37, 473, DateTimeKind.Utc).AddTicks(3978) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "Name" },
                values: new object[] { new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AuditLogs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 9, 20, 9, 45, 45, 333, DateTimeKind.Utc).AddTicks(835));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 9, 20, 9, 45, 45, 331, DateTimeKind.Utc).AddTicks(7859));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 9, 20, 9, 45, 45, 331, DateTimeKind.Utc).AddTicks(8162));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 9, 20, 9, 45, 45, 331, DateTimeKind.Utc).AddTicks(8164));

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "ExpiryDate" },
                values: new object[] { new DateTime(2025, 9, 20, 9, 45, 45, 332, DateTimeKind.Utc).AddTicks(8386), new DateTime(2027, 9, 20, 9, 45, 45, 332, DateTimeKind.Utc).AddTicks(7637) });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "ExpiryDate" },
                values: new object[] { new DateTime(2025, 9, 20, 9, 45, 45, 332, DateTimeKind.Utc).AddTicks(8394), new DateTime(2027, 9, 20, 9, 45, 45, 332, DateTimeKind.Utc).AddTicks(8389) });

            migrationBuilder.UpdateData(
                table: "Medicines",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "ExpiryDate" },
                values: new object[] { new DateTime(2025, 9, 20, 9, 45, 45, 332, DateTimeKind.Utc).AddTicks(8397), new DateTime(2026, 9, 20, 9, 45, 45, 332, DateTimeKind.Utc).AddTicks(8396) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "Name" },
                values: new object[] { new DateTime(2025, 9, 20, 9, 45, 45, 332, DateTimeKind.Utc).AddTicks(9780), "Admin User" });
        }
    }
}
