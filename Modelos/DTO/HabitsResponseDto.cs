namespace Api_Habitus.Models.DTO
{
    public class HabitsResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<HabitDto> Habits { get; set; } = new List<HabitDto>();
        public int Count => Habits?.Count ?? 0;

        public HabitsResponseDto()
        {
        }

        public HabitsResponseDto(bool success, string message, List<HabitDto> habits)
        {
            Success = success;
            Message = message;
            Habits = habits ?? new List<HabitDto>();
        }
    }
}

