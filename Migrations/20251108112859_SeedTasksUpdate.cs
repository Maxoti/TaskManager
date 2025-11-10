using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskManager.Migrations
{
    /// <inheritdoc />
    public partial class SeedTasksUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Tasktbl",
                columns: new[] { "Id", "Description", "IsComplete", "Title" },
                values: new object[,]
                {
                    { 4, "Test API endpoints with Postman", false, "API Testing" },
                    { 5, "Implement login, registration, and role-based access", false, "Authentication Setup" },
                    { 6, "Add proper error handling and logging", false, "Error Handling" },
                    { 7, "Connect frontend with backend API endpoints", false, "Frontend Integration" },
                    { 8, "Deploy the application to a server", false, "Deployment" },
                    { 9, "Write unit tests for critical functions", false, "Unit Testing" },
                    { 10, "Write project documentation and README", false, "Documentation" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tasktbl",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Tasktbl",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Tasktbl",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Tasktbl",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Tasktbl",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Tasktbl",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Tasktbl",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
