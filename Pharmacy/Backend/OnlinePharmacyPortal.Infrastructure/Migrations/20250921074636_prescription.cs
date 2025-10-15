using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlinePharmacyPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class prescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "Prescriptions",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileName",
                table: "Prescriptions");
        }
    }
}
