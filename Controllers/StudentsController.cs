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
        }
    }
