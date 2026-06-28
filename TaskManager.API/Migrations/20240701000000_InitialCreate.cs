using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskManager.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    AssignedTo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "Title", "Description", "Status", "Priority", "AssignedTo", "CreatedDate", "ModifiedDate", "IsDeleted" },
                values: new object[,]
                {
                    { 1, "Set up CI/CD pipeline", "Configure GitHub Actions for automated build and deployment to staging environment.", 2, 2, "Alice Chen", new DateTime(2024, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 11, 0, 0, 0, 0, DateTimeKind.Utc), false },
                    { 2, "Design system audit", "Review existing UI components and consolidate into a shared design system.", 1, 1, "Ben Torres", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 26, 0, 0, 0, 0, DateTimeKind.Utc), false },
                    { 3, "Database query optimisation", "Profile and optimise slow queries identified in the production logs.", 0, 3, "Carol Nguyen", new DateTime(2024, 6, 21, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 21, 0, 0, 0, 0, DateTimeKind.Utc), false },
                    { 4, "Write unit tests for auth module", "Achieve >80% code coverage on the authentication service.", 1, 2, "Dan Park", new DateTime(2024, 6, 16, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc), false },
                    { 5, "Update API documentation", "Sync Swagger/OpenAPI docs with latest endpoint changes from v2.3 release.", 0, 0, "Eve Sharma", new DateTime(2024, 6, 23, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 23, 0, 0, 0, 0, DateTimeKind.Utc), false },
                    { 6, "Implement rate limiting", "Add per-user rate limiting to public API endpoints to prevent abuse.", 3, 2, "Alice Chen", new DateTime(2024, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 29, 0, 0, 0, 0, DateTimeKind.Utc), false },
                    { 7, "Mobile responsive fixes", "Fix layout issues on screens below 375px width identified in the QA report.", 2, 1, "Ben Torres", new DateTime(2024, 6, 11, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 17, 0, 0, 0, 0, DateTimeKind.Utc), false },
                    { 8, "Security dependency updates", "Patch all npm and NuGet packages flagged in the latest Dependabot alerts.", 0, 3, "Carol Nguyen", new DateTime(2024, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc), false },
                    { 9, "Onboarding flow redesign", "Redesign the new user onboarding flow based on usability study feedback.", 0, 1, "Eve Sharma", new DateTime(2024, 6, 25, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 25, 0, 0, 0, 0, DateTimeKind.Utc), false },
                    { 10, "Error monitoring integration", "Integrate Sentry for real-time error tracking across API and frontend.", 1, 1, "Dan Park", new DateTime(2024, 6, 13, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 24, 0, 0, 0, 0, DateTimeKind.Utc), false },
                    { 11, "GDPR data export feature", "Build a self-serve data export endpoint so users can download their data.", 0, 2, "Alice Chen", new DateTime(2024, 6, 27, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 27, 0, 0, 0, 0, DateTimeKind.Utc), false },
                    { 12, "Caching layer for product listings", "Implement Redis caching for the high-traffic product listing queries.", 3, 2, "Carol Nguyen", new DateTime(2024, 6, 22, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 30, 0, 0, 0, 0, DateTimeKind.Utc), false }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Tasks");
        }
    }
}
