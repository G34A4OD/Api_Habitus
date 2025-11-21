using System.ComponentModel.DataAnnotations;

namespace Api_Habitus.Models.DTO
{
    public class HabitDto
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "El título es requerido")]
        [StringLength(200, ErrorMessage = "El título no puede exceder 200 caracteres")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La meta no puede exceder 500 caracteres")]
        public string? Goal { get; set; }

        [StringLength(100, ErrorMessage = "La categoría no puede exceder 100 caracteres")]
        public string? Category { get; set; }

        [Required(ErrorMessage = "El tipo es requerido")]
        [StringLength(50, ErrorMessage = "El tipo no puede exceder 50 caracteres")]
        public string Type { get; set; } = string.Empty;

        public bool Completed { get; set; } = false;

        [Range(0, int.MaxValue, ErrorMessage = "Los puntos deben ser mayor o igual a 0")]
        public int Points { get; set; } = 10;

        [Range(0, double.MaxValue, ErrorMessage = "El valor objetivo debe ser mayor o igual a 0")]
        public double TargetValue { get; set; } = 0.0;

        [StringLength(50)]
        public string? TargetUnit { get; set; }

        // Campos adicionales opcionales
        [Range(1, int.MaxValue, ErrorMessage = "Las páginas por día deben ser mayor a 0")]
        public int? PagesPerDay { get; set; }

        [StringLength(500)]
        public string? ReminderTimes { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La duración en minutos debe ser mayor a 0")]
        public int? DurationMinutes { get; set; }

        public bool? DndMode { get; set; }

        public int? MusicId { get; set; }

        public bool? JournalEnabled { get; set; }

        [StringLength(200)]
        public string? GymDays { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Los vasos de agua deben ser mayor a 0")]
        public int? WaterGoalGlasses { get; set; }

        public bool? OneClickComplete { get; set; }

        public bool? EnglishMode { get; set; }

        public bool? CodingMode { get; set; }

        [StringLength(100)]
        public string? HabitIcon { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

