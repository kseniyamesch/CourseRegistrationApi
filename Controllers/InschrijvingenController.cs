using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CourseRegistrationApi.Data;
using CourseRegistrationApi.Dtos;
using CourseRegistrationApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CourseRegistrationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InschrijvingenController : ControllerBase
    {
        private readonly CourseContext _context;

        public InschrijvingenController(CourseContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InschrijvingDto>>> GetInschrijvingen()
        {
            return await _context.Inschrijvingen
            .Include(i=>i.Student)
            .Include(i=>i.Cursus)
            .Select(i => new InschrijvingDto
            {
                Id = i.Id,
                StudentId = i.StudentId,
                StudentNaam = i.Student.Voornaam + " " + i.Student.Naam,
                CursusId = i.CursusId,
                CursusNaam = i.Cursus.Naam,
                IsWaitingList = i.IsWaitingList
            }).ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterStudent(InschrijvingDto dto)
        {
            var cursus = await _context.Cursussen.FindAsync(dto.CursusId);
            if (cursus == null) return NotFound("Cursus is niet gevonden");

            var student = await _context.Students.FindAsync(dto.StudentId);
            if (student == null) return NotFound("Student is niet gevonden");

            if (await _context.Inschrijvingen.AnyAsync(i => i.StudentId == dto.StudentId && i.CursusId == dto.CursusId))
                return BadRequest("Student is al ingeschrijven aan deze cursus");

            var inschrijving = new Inschrijving
            {
                StudentId = dto.StudentId,
                CursusId = dto.CursusId,
                IsWaitingList = cursus.HuidigAantalIngeschreven >= cursus.MaxStudenten
            };

            if (!inschrijving.IsWaitingList)
                cursus.HuidigAantalIngeschreven++;


            _context.Inschrijvingen.Add(inschrijving);
            await _context.SaveChangesAsync();

            var response = new InschrijvingDto
            {
                Id = inschrijving.Id,
                StudentId = inschrijving.StudentId,
                CursusId = inschrijving.CursusId,
                IsWaitingList = inschrijving.IsWaitingList
            };

            return Ok(response);
        }
    }
}