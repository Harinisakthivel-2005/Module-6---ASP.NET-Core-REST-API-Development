using Microsoft.AspNetCore.Mvc;
using StudentDirectoryApi.Models;

namespace StudentDirectoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    // "static" = one single list shared by ALL requests while the app runs.
    private static readonly List<Student> _students = new()
    {
        new Student { Id = 1, Name = "Arun Kumar",  Department = "Computer Science" },
        new Student { Id = 2, Name = "Priya Devi",  Department = "Electronics" },
        new Student { Id = 3, Name = "Karthik Raj", Department = "Mechanical" }
    };

    // Next ID to give. Starts at 4 because 1, 2, 3 are already used.
    private static int _nextId = 4;

    // GET /api/students
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Student>> GetAllStudents()
    {
        return Ok(_students);
    }

    // GET /api/students/2
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Student> GetStudentById(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            return NotFound(new { message = $"Student with ID {id} was not found." });
        }

        return Ok(student);
    }

    // POST /api/students
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Student> AddStudent([FromBody] Student newStudent)
    {
        // [ApiController] already checks [Required]/[StringLength] and returns 400.
        // This extra check catches names made only of spaces, e.g. "   ".
        if (string.IsNullOrWhiteSpace(newStudent.Name) ||
            string.IsNullOrWhiteSpace(newStudent.Department))
        {
            return BadRequest(new { message = "Name and Department cannot be empty or spaces only." });
        }

        // Ignore any Id sent by the client; the server decides the Id.
        newStudent.Id = _nextId++;
        newStudent.Name = newStudent.Name.Trim();
        newStudent.Department = newStudent.Department.Trim();

        _students.Add(newStudent);

        return CreatedAtAction(nameof(GetStudentById), new { id = newStudent.Id }, newStudent);
    }

    // DELETE /api/students/2
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteStudent(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            return NotFound(new { message = $"Student with ID {id} was not found." });
        }

        _students.Remove(student);

        return Ok(new { message = $"Student with ID {id} deleted successfully." });
    }
}
