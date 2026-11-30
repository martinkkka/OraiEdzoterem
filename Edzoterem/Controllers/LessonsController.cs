using Edzoterem.Models;
using Edzoterem.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Edzoterem.Controllers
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
        public async Task<IActionResult> NewLesson([FromBody] NewLessonDto newLesson)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = newLesson.Name,
                    Trainer = newLesson.Trainer,
                    DurationMinutes = newLesson.DurationMinutes,
                    Level = newLesson.Level,
                    RegTime = DateTime.Now
                };

                await _context.Lessons.AddAsync(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Sikeres rögzítés.", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = "" });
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
                    return NotFound(new { message = "Nincs megjeleníthető óra.", result = "" });
                }

                return Ok(new { message = "Sikeres lekérdezés.", result = lessons });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = "" });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> ById(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return NotFound(new { message = "Nincs ilyen óra.", result = "" });
                }

                return Ok(new { message = "Sikeres lekérdezés.", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = "" });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateLessonDto updateLesson)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return NotFound(new { message = "Nincs ilyen óra.", result = "" });
                }

                lesson.Name = updateLesson.Name;
                lesson.Trainer = updateLesson.Trainer;
                lesson.DurationMinutes = updateLesson.DurationMinutes;
                lesson.Level = updateLesson.Level;

                await _context.SaveChangesAsync();

                return Ok(new { message = "Sikeres módosítás.", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = "" });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return NotFound(new { message = "Nincs ilyen óra.", result = "" });
                }

                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Sikeres törlés.", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = "" });
            }
        }
    }
}
