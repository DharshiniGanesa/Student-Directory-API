
using Microsoft.AspNetCore.Mvc;
using StudentDirectory.API.Models;

namespace StudentDirectory.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        // In-memory student data
        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Anu", Department = "CSE" },
            new Student { Id = 2, Name = "Bala", Department = "ECE" },
            new Student { Id = 3, Name = "Kavin", Department = "IT" }
        };

        // GET: api/students
        // Get all students
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(students);
        }

        // GET: api/students/1
        // Get student by ID
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound("Student not found.");
            }

            return Ok(student);
        }

        // POST: api/students
        // Add a new student
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            if (students.Any(s => s.Id == student.Id))
            {
                return BadRequest("Student ID already exists.");
            }

            students.Add(student);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student
            );
        }

        // DELETE: api/students/1
        // Delete student by ID
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound("Student not found.");
            }

            students.Remove(student);

            return Ok("Student deleted successfully.");
        }
    }
}
