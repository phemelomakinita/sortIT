
using Microsoft.EntityFrameworkCore;
using sortIT.Models;

namespace sortIT.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Database tables
        public DbSet<User> Users { get; set; }
        public DbSet<Note> Notes { get; set; }
        public DbSet<Summary> Summaries { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User - Note (One-to-Many)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Notes)
                .WithOne(n => n.User)
                .HasForeignKey(n => n.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            // Note - Summary (One-to-One)
            modelBuilder.Entity<Note>()
                .HasOne(n => n.Summary)
                .WithOne(s => s.Note)
                .HasForeignKey<Summary>(s => s.NoteID)
                .OnDelete(DeleteBehavior.Cascade);

            // Note - TaskItem (One-to-Many)
            modelBuilder.Entity<Note>()
                .HasMany(n => n.Tasks)
                .WithOne(t => t.Note)
                .HasForeignKey(t => t.NoteID)
                .OnDelete(DeleteBehavior.Cascade);

            // Store enums as readable strings
            modelBuilder.Entity<TaskItem>()
                .Property(t => t.Priority)
                .HasConversion<string>();

            modelBuilder.Entity<TaskItem>()
                .Property(t => t.Status)
                .HasConversion<string>();

            // Seed a user for the prototype
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserID = 1,
                    Name = "Phemelo Makinita",
                    Email = "demo@sortit.local",
                    CreatedAt = new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}
