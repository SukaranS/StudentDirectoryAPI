
using Microsoft.AspNetCore.Mvc;
using StudentDirectoryAPI.Models;

namespace StudentDirectoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        // Static list stores student records while the application runs.
        private static readonly List<Student> students = new List<Student>
        {
            new Student
            {
                Id = 1,
                Name = "Arun",
                Department = "Computer Science"
            },
            new Student
            {
                Id = 2,
                Name = "Priya",
                Department = "Information Technology"
            },
            new Student
            {
                Id = 3,
                Name = "Karthik",
                Department = "Mechanical"
            }
        };

        // GET: api/students
        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetAllStudents()
        {
            return Ok(students);
        }

        // GET: api/students/2
        [HttpGet("{id}")]
        public ActionResult<Student> GetStudentById(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public ActionResult<Student> AddStudent(Student student)
        {
            // Prevent duplicate student IDs.
            if (students.Any(s => s.Id == student.Id))
            {
                return Conflict($"Student with ID {student.Id} already exists.");
            }

            students.Add(student);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student
            );
        }

        // DELETE: api/students/2
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            students.Remove(student);

            return Ok(new
            {
                message = "Student deleted successfully."
            });
        }
    }
}
