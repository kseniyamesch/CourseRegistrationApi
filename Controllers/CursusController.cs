using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CourseRegistrationApi.Data;
using CourseRegistrationApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace CourseRegistrationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class CursusController : ControllerBase
    {
        private readonly CourseContext _context;

        public CursusController(CourseContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cursus>>> GetCursussen() {
            return await _context.Cursussen.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Cursus>> AddCursus (Cursus cursus) {
            if(!ModelState.IsValid) return BadRequest(ModelState);
            _context.Cursussen.Add(cursus);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCursussen), new { id = cursus.Id}, cursus);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCursus (int id) {
            var cursus = await _context.Cursussen.FindAsync(id);
            if(cursus == null) {
                return NotFound();
            }
            _context.Remove(cursus);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Cursus verwijderd" });
        }
    }
}