
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StudentDirectoryApi.Models;

namespace StudentDirectoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ILogger<StudentsController> _logger;

    // Dependency Injection
    public StudentsController(ILogger<StudentsController> logger)
    {
        _logger = logger;
    }

    // In-memory student list
    private static readonly List<Student> _students = new()
    {
        new Student { Id = 1, Name = "Arun Kumar", Department = "Computer Science" },
        new Student { Id = 2, Name = "Priya Devi", Department = "Electronics" },
        new Student { Id = 3, Name = "Karthik Raj", Department = "Mechanical" }
    };

    private static int _nextId = 4;

    // GET: api/students
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Student>> GetAllStudents()
    {
        _logger.LogInformation(
            "Retrieving all students. Total count: {StudentCount}",
            _students.Count);

        return Ok(_students);
    }

    // GET: api/students/2
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<Student> GetStudentById(int id)
    {
        try
        {
            var student = _students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                _logger.LogWarning(
                    "Student with ID {StudentId} was not found",
                    id);

                return NotFound(new
                {
                    message = $"Student with ID {id} was not found."
                });
            }

            _logger.LogInformation(
                "Student with ID {StudentId} retrieved successfully",
                id);

            return Ok(student);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unexpected error while retrieving student with ID {StudentId}",
                id);

            return StatusCode(500, new
            {
                message = "Internal server error."
            });
        }
    }

    // POST: api/students
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Student> AddStudent([FromBody] Student newStudent)
    {
        if (string.IsNullOrWhiteSpace(newStudent.Name) ||
            string.IsNullOrWhiteSpace(newStudent.Department))
        {
            return BadRequest(new
            {
                message = "Name and Department cannot be empty or spaces only."
            });
        }

        newStudent.Id = _nextId++;
        newStudent.Name = newStudent.Name.Trim();
        newStudent.Department = newStudent.Department.Trim();

        _students.Add(newStudent);

        _logger.LogInformation(
            "New student with ID {StudentId} added successfully",
            newStudent.Id);

        return CreatedAtAction(
            nameof(GetStudentById),
            new { id = newStudent.Id },
            newStudent);
    }

    // DELETE: api/students/2
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteStudent(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            _logger.LogWarning(
                "Cannot delete student. Student ID {StudentId} was not found",
                id);

            return NotFound(new
            {
                message = $"Student with ID {id} was not found."
            });
        }

        _students.Remove(student);

        _logger.LogInformation(
            "Student with ID {StudentId} deleted successfully",
            id);

        return Ok(new
        {
            message = $"Student with ID {id} deleted successfully."
        });
    }
}
