using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace sortIT.Migrations
{
    /// <inheritdoc />
    public partial class SeedDemoUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserID", "CreatedAt", "Email", "Name" },
                values: new object[] { 1, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), "demo@sortit.local", "Phemelo Makinita" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1);
        }
    }
}
