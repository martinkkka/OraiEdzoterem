using Edzoterem.Models;
using Edzoterem.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Edzoterem.Controllers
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
        public async Task<IActionResult> AssignLesson([FromBody] AssignLessonDto dto)
        {
            try
            {
                var member = await _context.Members.Include(x => x.Lessons).FirstOrDefaultAsync(x => x.Id == dto.MemberId);
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == dto.LessonId);

                if (member == null || lesson == null)
                {
                    return NotFound(new { message = "Hibás tag vagy óra azonosító.", result = "" });
                }

                if (member.Lessons.Any(x => x.Id == dto.LessonId))
                {
                    return Conflict(new { message = "Ez a tag már jelentkezett erre az órára.", result = "" });
                }

                member.Lessons.Add(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Sikeres jelentkezés.", result = dto });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = "" });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromBody] AssignLessonDto dto)
        {
            try
            {
                var member = await _context.Members.Include(x => x.Lessons).FirstOrDefaultAsync(x => x.Id == dto.MemberId);
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == dto.LessonId);

                if (member == null || lesson == null)
                {
                    return NotFound(new { message = "Hibás tag vagy óra azonosító.", result = "" });
                }

                var vanIlyen = member.Lessons.FirstOrDefault(x => x.Id == dto.LessonId);
                if (vanIlyen == null)
                {
                    return Conflict(new { message = "Nincs ilyen összerendelés.", result = "" });
                }

                member.Lessons.Remove(vanIlyen);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Összerendelés törölve.", result = dto });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = "" });
            }
        }

        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> AllMembersAllLessons()
        {
            try
            {
                var list = await _context.Members.Include(x => x.Lessons).ToListAsync();
                return Ok(new { message = "Sikeres lekérdezés.", result = list });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = "" });
            }
        }

        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons(Guid id)
        {
            try
            {
                var member = await _context.Members.Include(x => x.Lessons).FirstOrDefaultAsync(x => x.Id == id);

                if (member == null)
                {
                    return NotFound(new { message = "Nincs ilyen tag.", result = "" });
                }

                return Ok(new { message = "Sikeres lekérdezés.", result = member });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = "" });
            }
        }
    }
}
