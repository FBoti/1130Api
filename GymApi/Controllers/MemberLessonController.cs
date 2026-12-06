using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("memberlesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson([FromBody] MemberLessonDto memberLessonDto)
        {
            try
            {
                var member = await _context.Members
                    .Include(m => m.Lessons)
                    .FirstOrDefaultAsync(m => m.Id == memberLessonDto.MemberId);

                var lesson = await _context.Lessons
                    .FirstOrDefaultAsync(l => l.Id == memberLessonDto.LessonId);

                if (member == null || lesson == null)
                {
                    return Valasz(404, "Hibás azonosító: nincs ilyen tag vagy óra!", null);
                }

                if (member.Lessons.Any(l => l.Id == memberLessonDto.LessonId))
                {
                    return Valasz(409, "Ez a tag már jelentkezett erre az órára!", null);
                }

                member.Lessons.Add(lesson);
                await _context.SaveChangesAsync();

                return Valasz(201, "A tag sikeresen jelentkezett az órára!", new { memberLessonDto.MemberId, memberLessonDto.LessonId });
            }
            catch (Exception e)
            {
                return Valasz(400, "Hiba történt a jelentkezés mentésekor: " + e.Message, null);
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromBody] MemberLessonDto memberLessonDto)
        {
            try
            {
                var member = await _context.Members
                    .Include(m => m.Lessons)
                    .FirstOrDefaultAsync(m => m.Id == memberLessonDto.MemberId);

                var lesson = await _context.Lessons
                    .FirstOrDefaultAsync(l => l.Id == memberLessonDto.LessonId);

                if (member == null || lesson == null)
                {
                    return Valasz(404, "Hibás azonosító: nincs ilyen tag vagy óra!", null);
                }

                if (!member.Lessons.Any(l => l.Id == memberLessonDto.LessonId))
                {
                    return Valasz(409, "Ez a tag nem jelentkezett erre az órára!", null);
                }

                member.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return Valasz(200, "A jelentkezés sikeresen törölve!", new { memberLessonDto.MemberId, memberLessonDto.LessonId });
            }
            catch (Exception e)
            {
                return Valasz(400, "Hiba történt a jelentkezés törlésekor: " + e.Message, null);
            }
        }

        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> AllMembersAllLessons()
        {
            try
            {
                var members = await _context.Members
                    .Include(m => m.Lessons)
                    .ToListAsync();

                return Valasz(200, "Az összes tag az óráival.", members);
            }
            catch (Exception e)
            {
                return Valasz(400, "Hiba történt a lekérdezés során: " + e.Message, null);
            }
        }

        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons([FromQuery] Guid id)
        {
            try
            {
                var member = await _context.Members
                    .Include(m => m.Lessons)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (member == null)
                {
                    return Valasz(404, "A tag nem található!", null);
                }

                return Valasz(200, member.Name + " óráinak listája.", member.Lessons);
            }
            catch (Exception e)
            {
                return Valasz(400, "Hiba történt a lekérdezés során: " + e.Message, null);
            }
        }

        private IActionResult Valasz(int statusCode, string message, object? result)
        {
            return StatusCode(statusCode, new { message, result });
        }
    }
}
