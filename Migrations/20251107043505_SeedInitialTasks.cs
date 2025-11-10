using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskManager.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Tasktbl",
                columns: new[] { "Id", "Description", "IsComplete", "Title" },
                values: new object[,]
                {
                    { 1, "Configure database and connection strings", false, "Database Setup" },
                    { 2, "Build frontend layout for the dashboard", false, "UI Design" },
                    { 3, "Implement API endpoints and business logic", false, "Backend Logic" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tasktbl",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tasktbl",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Tasktbl",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
