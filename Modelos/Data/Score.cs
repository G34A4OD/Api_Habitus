using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api_Habitus.Models.Data
{
    public class Score
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public long HabitId { get; set; }

        [Required]
        [StringLength(200)]
        public string HabitTitle { get; set; } = string.Empty;

        [Required]
        public int Points { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime Date { get; set; } = DateTime.UtcNow;

        // Propiedad de navegación
        [ForeignKey("HabitId")]
        public virtual Habit? Habit { get; set; }
    }
}

