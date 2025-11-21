using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api_Habitus.Models.Data
{
    public class Habit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Goal { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; } = string.Empty; // EXERCISE, WALK, READ, etc.

        public bool Completed { get; set; } = false;

        public int Points { get; set; } = 10;

        public double TargetValue { get; set; } = 0.0;

        [StringLength(50)]
        public string? TargetUnit { get; set; }

        // Campos adicionales por tipo de hábito
        public int? PagesPerDay { get; set; }

        [StringLength(500)]
        public string? ReminderTimes { get; set; } // JSON string

        public int? DurationMinutes { get; set; }

        public bool? DndMode { get; set; }

        public int? MusicId { get; set; }

        public bool? JournalEnabled { get; set; }

        [StringLength(200)]
        public string? GymDays { get; set; } // JSON string

        public int? WaterGoalGlasses { get; set; }

        public bool? OneClickComplete { get; set; }

        public bool? EnglishMode { get; set; }

        public bool? CodingMode { get; set; }

        [StringLength(100)]
        public string? HabitIcon { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relación con Score (un hábito puede tener muchos scores)
        public virtual ICollection<Score> Scores { get; set; } = new List<Score>();
    }
}

