using Microsoft.EntityFrameworkCore;

namespace Api_Habitus.Models.Data
{
    public class ApiContext : DbContext
    {
        public ApiContext(DbContextOptions<ApiContext> options) : base(options)
        {
        }

        public DbSet<Habit> Habits { get; set; }
        public DbSet<Score> Scores { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración de la relación Habit -> Score
            modelBuilder.Entity<Score>()
                .HasOne(s => s.Habit)
                .WithMany(h => h.Scores)
                .HasForeignKey(s => s.HabitId)
                .OnDelete(DeleteBehavior.Cascade); // Si se elimina un hábito, se eliminan sus scores

            // Índices para mejorar el rendimiento
            modelBuilder.Entity<Habit>()
                .HasIndex(h => h.Type)
                .HasDatabaseName("IX_Habits_Type");

            modelBuilder.Entity<Habit>()
                .HasIndex(h => h.Completed)
                .HasDatabaseName("IX_Habits_Completed");

            modelBuilder.Entity<Habit>()
                .HasIndex(h => h.CreatedAt)
                .HasDatabaseName("IX_Habits_CreatedAt");

            modelBuilder.Entity<Score>()
                .HasIndex(s => s.HabitId)
                .HasDatabaseName("IX_Scores_HabitId");

            modelBuilder.Entity<Score>()
                .HasIndex(s => s.Date)
                .HasDatabaseName("IX_Scores_Date");
        }
    }
}

