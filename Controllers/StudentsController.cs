using Microsoft.AspNetCore.Mvc;

using LearningApplication.Models;

using System.Text.Json;

using System.Security.Cryptography.X509Certificates;

namespace LearningApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly List<Student> students;

        public StudentsController(IWebHostEnvironment env)
        {
            string filePath = Path.Combine(
                env.ContentRootPath,
                "TestingJSON",
                "students.json"
                );

            string jsonData = System.IO.File.ReadAllText(filePath);

            students = JsonSerializer.Deserialize<List<Student>>(
                jsonData,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
                ) ?? new List<Student>();
        }

            [HttpGet]
            public IActionResult GetAllStudents()
            {
                return Ok(students);
            }

        [HttpGet("search")]
        public IActionResult GetStudentByName([FromQuery] string name)
        {
            var student = students.FirstOrDefault(
                s => s.FirstName.Equals(name, StringComparison.OrdinalIgnoreCase)
                );

            if(student == null)
            {
                return NotFound("Student not found");
            }

            int totalMarks = student.Subjects.Sum(s => s.Marks);

            return Ok(new
            {
                student.FirstName,
                student.LastName,
                student.Std,
                student.Subjects,
                TotalMarks = totalMarks
            });
        }

       [HttpGet("Top3")]
       public IActionResult GetTopStudents()
        {
            var topStudents = students
                .Select(s => new
                {
                    Student = s,
                    TotalMarks = s.Subjects.Sum(subject => subject.Marks)
                })
                .OrderByDescending(x => x.TotalMarks)
                .Take(3)
                .Select(x => new
                {
                    x.Student.FirstName,
                    x.Student.LastName,
                    x.Student.Std,
                    x.TotalMarks
                })
                .ToList();

            return Ok(topStudents);
        }

        [HttpGet("by-std")]
        public IActionResult GetStudentByStd([FromQuery] int std)
        {
            var filteredStudent = students
                                   .Where(s => s.Std == std)
                                   .ToList();

            if(!filteredStudent.Any())
            {
                return NotFound("No students found in this class");
            }
            return Ok(filteredStudent);
        }
        }
    }
