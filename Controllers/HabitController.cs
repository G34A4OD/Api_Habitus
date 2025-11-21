using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api_Habitus.Models.Data;
using Api_Habitus.Models.DTO;

namespace Api_Habitus.Controllers
{
    [ApiController]
    [Route("api/v1/habits")]
    public class HabitController : ControllerBase
    {
        private readonly ApiContext _dbContext;
        private readonly ILogger<HabitController> _logger;

        public HabitController(ApiContext dbContext, ILogger<HabitController> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todos los hábitos
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<HabitsResponseDto>> GetAllHabits()
        {
            try
            {
                var habits = await _dbContext.Habits
                    .OrderByDescending(h => h.CreatedAt)
                    .ToListAsync();

                var habitDtos = habits.Select(h => MapToDto(h)).ToList();

                var response = new HabitsResponseDto
                {
                    Success = true,
                    Message = "Hábitos obtenidos correctamente",
                    Habits = habitDtos
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener hábitos");
                return StatusCode(500, new HabitsResponseDto
                {
                    Success = false,
                    Message = "Error al obtener hábitos: " + ex.Message,
                    Habits = new List<HabitDto>()
                });
            }
        }

        /// <summary>
        /// Obtiene un hábito por su ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<HabitDto>> GetHabitById(long id)
        {
            try
            {
                var habit = await _dbContext.Habits.FindAsync(id);

                if (habit == null)
                {
                    return NotFound(new { error = "Hábito no encontrado", message = $"No se encontró un hábito con ID {id}" });
                }

                return Ok(MapToDto(habit));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener hábito {HabitId}", id);
                return StatusCode(500, new { error = "Error interno del servidor", message = ex.Message });
            }
        }

        /// <summary>
        /// Crea un nuevo hábito
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<HabitDto>> CreateHabit([FromBody] HabitDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var habit = new Habit
                {
                    Title = dto.Title,
                    Goal = dto.Goal,
                    Category = dto.Category,
                    Type = dto.Type,
                    Completed = dto.Completed,
                    Points = dto.Points,
                    TargetValue = dto.TargetValue,
                    TargetUnit = dto.TargetUnit,
                    PagesPerDay = dto.PagesPerDay,
                    ReminderTimes = dto.ReminderTimes,
                    DurationMinutes = dto.DurationMinutes,
                    DndMode = dto.DndMode,
                    MusicId = dto.MusicId,
                    JournalEnabled = dto.JournalEnabled,
                    GymDays = dto.GymDays,
                    WaterGoalGlasses = dto.WaterGoalGlasses,
                    OneClickComplete = dto.OneClickComplete,
                    EnglishMode = dto.EnglishMode,
                    CodingMode = dto.CodingMode,
                    HabitIcon = dto.HabitIcon,
                    CreatedAt = DateTime.UtcNow
                };

                _dbContext.Habits.Add(habit);
                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("Hábito creado con ID {HabitId}", habit.Id);

                return CreatedAtAction(nameof(GetHabitById), new { id = habit.Id }, MapToDto(habit));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear hábito");
                return StatusCode(500, new { error = "Error al crear hábito", message = ex.Message });
            }
        }

        /// <summary>
        /// Actualiza un hábito existente
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<HabitDto>> UpdateHabit(long id, [FromBody] HabitDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var habit = await _dbContext.Habits.FindAsync(id);

                if (habit == null)
                {
                    return NotFound(new { error = "Hábito no encontrado", message = $"No se encontró un hábito con ID {id}" });
                }

                // Actualizar propiedades
                habit.Title = dto.Title;
                habit.Goal = dto.Goal;
                habit.Category = dto.Category;
                habit.Type = dto.Type;
                habit.Completed = dto.Completed;
                habit.Points = dto.Points;
                habit.TargetValue = dto.TargetValue;
                habit.TargetUnit = dto.TargetUnit;
                habit.PagesPerDay = dto.PagesPerDay;
                habit.ReminderTimes = dto.ReminderTimes;
                habit.DurationMinutes = dto.DurationMinutes;
                habit.DndMode = dto.DndMode;
                habit.MusicId = dto.MusicId;
                habit.JournalEnabled = dto.JournalEnabled;
                habit.GymDays = dto.GymDays;
                habit.WaterGoalGlasses = dto.WaterGoalGlasses;
                habit.OneClickComplete = dto.OneClickComplete;
                habit.EnglishMode = dto.EnglishMode;
                habit.CodingMode = dto.CodingMode;
                habit.HabitIcon = dto.HabitIcon;

                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("Hábito actualizado con ID {HabitId}", id);

                return Ok(MapToDto(habit));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar hábito {HabitId}", id);
                return StatusCode(500, new { error = "Error al actualizar hábito", message = ex.Message });
            }
        }

        /// <summary>
        /// Elimina un hábito
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<HabitsResponseDto>> DeleteHabit(long id)
        {
            try
            {
                var habit = await _dbContext.Habits.FindAsync(id);

                if (habit == null)
                {
                    return NotFound(new HabitsResponseDto
                    {
                        Success = false,
                        Message = $"No se encontró un hábito con ID {id}",
                        Habits = new List<HabitDto>()
                    });
                }

                _dbContext.Habits.Remove(habit);
                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("Hábito eliminado con ID {HabitId}", id);

                return Ok(new HabitsResponseDto
                {
                    Success = true,
                    Message = "Hábito eliminado correctamente",
                    Habits = new List<HabitDto>()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar hábito {HabitId}", id);
                return StatusCode(500, new HabitsResponseDto
                {
                    Success = false,
                    Message = "Error al eliminar hábito: " + ex.Message,
                    Habits = new List<HabitDto>()
                });
            }
        }

        /// <summary>
        /// Sincroniza múltiples hábitos (útil para sincronización batch desde la app móvil)
        /// </summary>
        [HttpPost("sync")]
        public async Task<ActionResult<HabitsResponseDto>> SyncHabits([FromBody] List<HabitDto> habitsDto)
        {
            try
            {
                if (habitsDto == null || !habitsDto.Any())
                {
                    return BadRequest(new HabitsResponseDto
                    {
                        Success = false,
                        Message = "La lista de hábitos no puede estar vacía",
                        Habits = new List<HabitDto>()
                    });
                }

                var syncedHabits = new List<HabitDto>();

                foreach (var dto in habitsDto)
                {
                    if (dto.Id > 0)
                    {
                        // Actualizar hábito existente
                        var existingHabit = await _dbContext.Habits.FindAsync(dto.Id);
                        if (existingHabit != null)
                        {
                            existingHabit.Title = dto.Title;
                            existingHabit.Goal = dto.Goal;
                            existingHabit.Category = dto.Category;
                            existingHabit.Type = dto.Type;
                            existingHabit.Completed = dto.Completed;
                            existingHabit.Points = dto.Points;
                            existingHabit.TargetValue = dto.TargetValue;
                            existingHabit.TargetUnit = dto.TargetUnit;
                            existingHabit.PagesPerDay = dto.PagesPerDay;
                            existingHabit.ReminderTimes = dto.ReminderTimes;
                            existingHabit.DurationMinutes = dto.DurationMinutes;
                            existingHabit.DndMode = dto.DndMode;
                            existingHabit.MusicId = dto.MusicId;
                            existingHabit.JournalEnabled = dto.JournalEnabled;
                            existingHabit.GymDays = dto.GymDays;
                            existingHabit.WaterGoalGlasses = dto.WaterGoalGlasses;
                            existingHabit.OneClickComplete = dto.OneClickComplete;
                            existingHabit.EnglishMode = dto.EnglishMode;
                            existingHabit.CodingMode = dto.CodingMode;
                            existingHabit.HabitIcon = dto.HabitIcon;

                            syncedHabits.Add(MapToDto(existingHabit));
                        }
                    }
                    else
                    {
                        // Crear nuevo hábito
                        var newHabit = new Habit
                        {
                            Title = dto.Title,
                            Goal = dto.Goal,
                            Category = dto.Category,
                            Type = dto.Type,
                            Completed = dto.Completed,
                            Points = dto.Points,
                            TargetValue = dto.TargetValue,
                            TargetUnit = dto.TargetUnit,
                            PagesPerDay = dto.PagesPerDay,
                            ReminderTimes = dto.ReminderTimes,
                            DurationMinutes = dto.DurationMinutes,
                            DndMode = dto.DndMode,
                            MusicId = dto.MusicId,
                            JournalEnabled = dto.JournalEnabled,
                            GymDays = dto.GymDays,
                            WaterGoalGlasses = dto.WaterGoalGlasses,
                            OneClickComplete = dto.OneClickComplete,
                            EnglishMode = dto.EnglishMode,
                            CodingMode = dto.CodingMode,
                            HabitIcon = dto.HabitIcon,
                            CreatedAt = DateTime.UtcNow
                        };

                        _dbContext.Habits.Add(newHabit);
                        await _dbContext.SaveChangesAsync();

                        syncedHabits.Add(MapToDto(newHabit));
                    }
                }

                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("Sincronizados {Count} hábitos", syncedHabits.Count);

                return Ok(new HabitsResponseDto
                {
                    Success = true,
                    Message = $"Se sincronizaron {syncedHabits.Count} hábitos correctamente",
                    Habits = syncedHabits
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al sincronizar hábitos");
                return StatusCode(500, new HabitsResponseDto
                {
                    Success = false,
                    Message = "Error al sincronizar hábitos: " + ex.Message,
                    Habits = new List<HabitDto>()
                });
            }
        }

        /// <summary>
        /// Mapea un Habit a HabitDto
        /// </summary>
        private static HabitDto MapToDto(Habit habit)
        {
            return new HabitDto
            {
                Id = habit.Id,
                Title = habit.Title,
                Goal = habit.Goal,
                Category = habit.Category,
                Type = habit.Type,
                Completed = habit.Completed,
                Points = habit.Points,
                TargetValue = habit.TargetValue,
                TargetUnit = habit.TargetUnit,
                PagesPerDay = habit.PagesPerDay,
                ReminderTimes = habit.ReminderTimes,
                DurationMinutes = habit.DurationMinutes,
                DndMode = habit.DndMode,
                MusicId = habit.MusicId,
                JournalEnabled = habit.JournalEnabled,
                GymDays = habit.GymDays,
                WaterGoalGlasses = habit.WaterGoalGlasses,
                OneClickComplete = habit.OneClickComplete,
                EnglishMode = habit.EnglishMode,
                CodingMode = habit.CodingMode,
                HabitIcon = habit.HabitIcon,
                CreatedAt = habit.CreatedAt
            };
        }
    }
}

