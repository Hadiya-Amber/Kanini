using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Practices.Migrations
{
    /// <inheritdoc />
    public partial class update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "EventId", "Date", "Description", "Location", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "A conference about the latest in technology.", "New York", "Tech Conference 2023" },
                    { 2, new DateTime(2023, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "An expo focused on health and wellness products and services.", "Los Angeles", "Health & Wellness Expo" }
                });

            migrationBuilder.InsertData(
                table: "Participants",
                columns: new[] { "ParticipantId", "Email", "Name", "Phone", "SessionId" },
                values: new object[,]
                {
                    { 1, "alice@gmail.com", "Alice Johnson", "123-456-7890", null },
                    { 2, "bob@gmail.com", "Bob Smith", "987-654-3210", null }
                });

            migrationBuilder.InsertData(
                table: "Session",
                columns: new[] { "SessionId", "EndTime", "EventId", "Speaker", "StartTime", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 11, 15, 11, 0, 0, 0, DateTimeKind.Unspecified), 1, "Dr. Jane Smith", new DateTime(2023, 11, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), "The Future of AI" },
                    { 2, new DateTime(2023, 11, 15, 12, 30, 0, 0, DateTimeKind.Unspecified), 1, "John Doe", new DateTime(2023, 11, 15, 11, 30, 0, 0, DateTimeKind.Unspecified), "Cybersecurity Trends" },
                    { 3, new DateTime(2023, 12, 5, 11, 0, 0, 0, DateTimeKind.Unspecified), 2, "Dr. Emily White", new DateTime(2023, 12, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), "Nutrition for a Healthy Life" },
                    { 4, new DateTime(2023, 12, 5, 12, 30, 0, 0, DateTimeKind.Unspecified), 2, "Dr. Michael Brown", new DateTime(2023, 12, 5, 11, 30, 0, 0, DateTimeKind.Unspecified), "Mental Health Awareness" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Participants",
                keyColumn: "ParticipantId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Participants",
                keyColumn: "ParticipantId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Session",
                keyColumn: "SessionId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Session",
                keyColumn: "SessionId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Session",
                keyColumn: "SessionId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Session",
                keyColumn: "SessionId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 2);
        }
    }
}
