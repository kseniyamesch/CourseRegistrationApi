using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CourseRegistrationApi.Data;
using CourseRegistrationApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistrationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly CourseContext _context;
        public StudentsController(CourseContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents () {
            return await _context.Students.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudent (int id) {
            var student = await _context.Students.FindAsync(id);
            if(student == null) return NotFound(); 
            return student;

        }

        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent (Student student) {
            if(!ModelState.IsValid) return BadRequest(ModelState);
            _context.Students.Add(student);
            _context.SaveChanges();
            return Ok(student);
        }
    }
}