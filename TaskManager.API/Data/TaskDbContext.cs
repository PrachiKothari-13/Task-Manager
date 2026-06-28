using Microsoft.EntityFrameworkCore;
using TaskManager.API.Models;
using TaskManager.Shared.Models;
using TaskStatus = TaskManager.Shared.Models.TaskStatus;


namespace TaskManager.API.Data;

public class TaskDbContext : DbContext
{
    public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options) { }

    public DbSet<TaskItem> Tasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.AssignedTo).HasMaxLength(100);
            entity.Property(e => e.Status).HasConversion<int>();
            entity.Property(e => e.Priority).HasConversion<int>();
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Seed data - 10+ sample tasks
        modelBuilder.Entity<TaskItem>().HasData(
            new TaskItem
            {
                Id = 1,
                Title = "Set up CI/CD pipeline",
                Description = "Configure GitHub Actions for automated build and deployment to staging environment.",
                Status = TaskStatus.Done,
                Priority = TaskPriority.High,
                AssignedTo = "Alice Chen",
                CreatedDate = DateTime.UtcNow.AddDays(-30),
                ModifiedDate = DateTime.UtcNow.AddDays(-20),
                IsDeleted = false
            },
            new TaskItem
            {
                Id = 2,
                Title = "Design system audit",
                Description = "Review existing UI components and consolidate into a shared design system.",
                Status = TaskStatus.InProgress,
                Priority = TaskPriority.Medium,
                AssignedTo = "Ben Torres",
                CreatedDate = DateTime.UtcNow.AddDays(-25),
                ModifiedDate = DateTime.UtcNow.AddDays(-5),
                IsDeleted = false
            },
            new TaskItem
            {
                Id = 3,
                Title = "Database query optimisation",
                Description = "Profile and optimise slow queries identified in the production logs.",
                Status = TaskStatus.ToDo,
                Priority = TaskPriority.Critical,
                AssignedTo = "Carol Nguyen",
                CreatedDate = DateTime.UtcNow.AddDays(-10),
                ModifiedDate = DateTime.UtcNow.AddDays(-10),
                IsDeleted = false
            },
            new TaskItem
            {
                Id = 4,
                Title = "Write unit tests for auth module",
                Description = "Achieve >80% code coverage on the authentication service.",
                Status = TaskStatus.InProgress,
                Priority = TaskPriority.High,
                AssignedTo = "Dan Park",
                CreatedDate = DateTime.UtcNow.AddDays(-15),
                ModifiedDate = DateTime.UtcNow.AddDays(-3),
                IsDeleted = false
            },
            new TaskItem
            {
                Id = 5,
                Title = "Update API documentation",
                Description = "Sync Swagger/OpenAPI docs with latest endpoint changes from v2.3 release.",
                Status = TaskStatus.ToDo,
                Priority = TaskPriority.Low,
                AssignedTo = "Eve Sharma",
                CreatedDate = DateTime.UtcNow.AddDays(-8),
                ModifiedDate = DateTime.UtcNow.AddDays(-8),
                IsDeleted = false
            },
            new TaskItem
            {
                Id = 6,
                Title = "Implement rate limiting",
                Description = "Add per-user rate limiting to public API endpoints to prevent abuse.",
                Status = TaskStatus.Blocked,
                Priority = TaskPriority.High,
                AssignedTo = "Alice Chen",
                CreatedDate = DateTime.UtcNow.AddDays(-12),
                ModifiedDate = DateTime.UtcNow.AddDays(-2),
                IsDeleted = false
            },
            new TaskItem
            {
                Id = 7,
                Title = "Mobile responsive fixes",
                Description = "Fix layout issues on screens below 375px width identified in the QA report.",
                Status = TaskStatus.Done,
                Priority = TaskPriority.Medium,
                AssignedTo = "Ben Torres",
                CreatedDate = DateTime.UtcNow.AddDays(-20),
                ModifiedDate = DateTime.UtcNow.AddDays(-14),
                IsDeleted = false
            },
            new TaskItem
            {
                Id = 8,
                Title = "Security dependency updates",
                Description = "Patch all npm and NuGet packages flagged in the latest Dependabot alerts.",
                Status = TaskStatus.ToDo,
                Priority = TaskPriority.Critical,
                AssignedTo = "Carol Nguyen",
                CreatedDate = DateTime.UtcNow.AddDays(-3),
                ModifiedDate = DateTime.UtcNow.AddDays(-3),
                IsDeleted = false
            },
            new TaskItem
            {
                Id = 9,
                Title = "Onboarding flow redesign",
                Description = "Redesign the new user onboarding flow based on usability study feedback.",
                Status = TaskStatus.ToDo,
                Priority = TaskPriority.Medium,
                AssignedTo = "Eve Sharma",
                CreatedDate = DateTime.UtcNow.AddDays(-6),
                ModifiedDate = DateTime.UtcNow.AddDays(-6),
                IsDeleted = false
            },
            new TaskItem
            {
                Id = 10,
                Title = "Error monitoring integration",
                Description = "Integrate Sentry for real-time error tracking across API and frontend.",
                Status = TaskStatus.InProgress,
                Priority = TaskPriority.Medium,
                AssignedTo = "Dan Park",
                CreatedDate = DateTime.UtcNow.AddDays(-18),
                ModifiedDate = DateTime.UtcNow.AddDays(-7),
                IsDeleted = false
            },
            new TaskItem
            {
                Id = 11,
                Title = "GDPR data export feature",
                Description = "Build a self-serve data export endpoint so users can download their data.",
                Status = TaskStatus.ToDo,
                Priority = TaskPriority.High,
                AssignedTo = "Alice Chen",
                CreatedDate = DateTime.UtcNow.AddDays(-4),
                ModifiedDate = DateTime.UtcNow.AddDays(-4),
                IsDeleted = false
            },
            new TaskItem
            {
                Id = 12,
                Title = "Caching layer for product listings",
                Description = "Implement Redis caching for the high-traffic product listing queries.",
                Status = TaskStatus.Blocked,
                Priority = TaskPriority.High,
                AssignedTo = "Carol Nguyen",
                CreatedDate = DateTime.UtcNow.AddDays(-9),
                ModifiedDate = DateTime.UtcNow.AddDays(-1),
                IsDeleted = false
            }
        );
    }
}
