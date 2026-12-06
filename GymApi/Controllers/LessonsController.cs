using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> NewLesson([FromBody] NewLessonDto newLessonDto)
        {
            try
            {
                string? hiba = HibasAdat(newLessonDto.Name, newLessonDto.Trainer, newLessonDto.DurationMinutes, newLessonDto.Level);
                if (hiba != null)
                {
                    return Valasz(400, hiba, null);
                }

                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = newLessonDto.Name!,
                    Trainer = newLessonDto.Trainer!,
                    DurationMinutes = newLessonDto.DurationMinutes,
                    Level = newLessonDto.Level,
                    RegTime = DateTime.Now
                };

                await _context.Lessons.AddAsync(lesson);
                await _context.SaveChangesAsync();

                return Valasz(201, "Az óra sikeresen létrehozva!", lesson);
            }
            catch (Exception e)
            {
                return Valasz(400, "Hiba történt az óra mentésekor: " + e.Message, null);
            }
        }

        [HttpGet("allLesson")]
        public async Task<IActionResult> AllLesson()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();

                if (lessons.Count == 0)
                {
                    return Valasz(404, "Még nincs felvett óra!", null);
                }

                return Valasz(200, "Az órák listája.", lessons);
            }
            catch (Exception e)
            {
                return Valasz(400, "Hiba történt a lekérdezés során: " + e.Message, null);
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> ById([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);

                if (lesson == null)
                {
                    return Valasz(404, "Az óra nem található!", null);
                }

                return Valasz(200, "Az óra adatai.", lesson);
            }
            catch (Exception e)
            {
                return Valasz(400, "Hiba történt a lekérdezés során: " + e.Message, null);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromQuery] Guid id, [FromBody] UpdateLessonDto updateLessonDto)
        {
            try
            {
                string? hiba = HibasAdat(updateLessonDto.Name, updateLessonDto.Trainer, updateLessonDto.DurationMinutes, updateLessonDto.Level);
                if (hiba != null)
                {
                    return Valasz(400, hiba, null);
                }

                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);

                if (lesson == null)
                {
                    return Valasz(404, "Az óra nem található!", null);
                }

                lesson.Name = updateLessonDto.Name!;
                lesson.Trainer = updateLessonDto.Trainer!;
                lesson.DurationMinutes = updateLessonDto.DurationMinutes;
                lesson.Level = updateLessonDto.Level;

                await _context.SaveChangesAsync();

                return Valasz(200, "Az óra sikeresen módosítva!", lesson);
            }
            catch (Exception e)
            {
                return Valasz(400, "Hiba történt a módosítás során: " + e.Message, null);
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);

                if (lesson == null)
                {
                    return Valasz(404, "Az óra nem található!", null);
                }

                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return Valasz(200, "Az óra sikeresen törölve!", lesson);
            }
            catch (Exception e)
            {
                return Valasz(400, "Hiba történt a törlés során: " + e.Message, null);
            }
        }

        private IActionResult Valasz(int statusCode, string message, object? result)
        {
            return StatusCode(statusCode, new { message, result });
        }

        private static string? HibasAdat(string? name, string? trainer, int duration, int level)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(trainer))
            {
                return "Az óra nevének és az oktató nevének megadása kötelező!";
            }

            if (name.Length > 50 || trainer.Length > 50)
            {
                return "Az óra neve és az oktató neve legfeljebb 50 karakter lehet!";
            }

            if (duration <= 0 || level <= 0)
            {
                return "Az időtartamnak és a szintnek 0-nál nagyobb számnak kell lennie!";
            }

            return null;
        }
    }
}
