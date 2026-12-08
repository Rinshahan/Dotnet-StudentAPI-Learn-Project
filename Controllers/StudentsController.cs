using Microsoft.AspNetCore.Mvc;
using StudentApi.StudentModel;


[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ILogger<StudentsController> _logger;
    public StudentsController(ILogger<StudentsController> logger)
    {
        _logger = logger;
    }
    public static List<Student> students = new List<Student>
    {
        new Student {Id=1 ,CourseId = 1, Name = "Rinshahan"},
        new Student {Id=2 ,CourseId = 2, Name = "Anas"},
        new Student {Id=3 ,CourseId = 2, Name = "Anas"},
        new Student {Id=4 ,CourseId = 2, Name = "Anas"},
    };

    [HttpGet]
    public ActionResult GetAllStudents([FromQuery] int? courseId)
    {
        if (courseId is not null)
        {
            var filteredStudents = students.Where(student => student.CourseId == courseId);
            return Ok(ApiResponse<List<Student>>.Ok(filteredStudents.ToList(), "Students fetched successfully"));
        }
        return Ok(ApiResponse<List<Student>>.Ok(students.ToList(), "Students fetched successfully"));
    }

    [HttpGet("{id:int}")]
    public ActionResult GetStudentById(int id)
    {
        var findStudent = students.FirstOrDefault(student => student.Id == id);
        if (findStudent is null)
        {
            return NotFound(ApiResponse<Student>.Fail("Student not found"));
        }

        return Ok(ApiResponse<Student>.Ok(findStudent, "Student fetched successfully"));
    }

    [HttpPost]
    public ActionResult CreateStudent([FromBody] Student studentBody)
    {
        var findExisting = students.FirstOrDefault(student => student.Id == studentBody.Id);
        if (findExisting is not null)
        {
            return Conflict(ApiResponse<Student>.Fail("Student Already exists"));
        }
        students.Add(studentBody);
        return Ok(ApiResponse<Student>.Ok(studentBody, "Student created successfully"));
    }

    [HttpPut("{id:int}")]
    public ActionResult UpdateStudentById(int id, [FromBody] Student studentBody)
    {
        _logger.LogInformation("Update called with id {Id}, body {@Body}", id, studentBody);
        var findExisting = students.FirstOrDefault(student => student.Id == id);
        if (findExisting is null)
        {
            return NotFound(ApiResponse<Student>.Fail("Student not found"));
        }

        findExisting.CourseId = studentBody.CourseId;
        findExisting.Name = studentBody.Name;
        findExisting.Id = id;

        return Ok(ApiResponse<Student>.Ok(findExisting, "Student created successfully"));
    }

    [HttpDelete("{id:int}")]
    public ActionResult DeleteStudentById(int id)
    {
        _logger.LogInformation("Logging Delete By student API Param ID : {id}",id);
        var findExisting = students.FirstOrDefault(student => student.Id == id);
        if (findExisting is null)
        {
            return NotFound(ApiResponse<Student>.Fail("Student not found"));
        }

        students.Remove(findExisting);
        return Ok(ApiResponse<Student>.SuccessMessage("Student deleted successfully"));
    }
}