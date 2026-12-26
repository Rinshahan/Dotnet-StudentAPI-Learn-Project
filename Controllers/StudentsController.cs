using Microsoft.AspNetCore.Mvc;
using StudentApi.Services;
using StudentApi.StudentModel;


[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ILogger<StudentsController> _logger;
    private readonly IStudentService _studentService;
    public StudentsController(ILogger<StudentsController> logger, IStudentService studentService)
    {
        _logger = logger;
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<ActionResult> GetAllStudents([FromQuery] int? courseId)
    {
        var fetchedStudents = await this._studentService.GetAllAsync(courseId);
        return Ok(ApiResponse<List<Student>>.Ok(fetchedStudents.ToList(), "Students fetched successfully"));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult> GetStudentById(int id)
    {
        var findStudent = await _studentService.GetByIdAsync(id);
        if (findStudent is null)
        {
            return NotFound(ApiResponse<Student>.Fail("Student not found"));
        }

        return Ok(ApiResponse<Student>.Ok(findStudent, "Student fetched successfully"));
    }

    [HttpPost]
    public ActionResult CreateStudent([FromBody] Student studentBody)
    {
        var addStudent = _studentService.CreateAsync(studentBody);
        return Ok(ApiResponse<Student>.Ok(studentBody, "Student created successfully"));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> UpdateStudentById(int id, [FromBody] Student studentBody)
    {
        var findExisting = await _studentService.UpdateAsync(id, studentBody);
        return findExisting ? Ok(ApiResponse<Student>.SuccessMessage("Student updated successfully")) : NotFound(ApiResponse<Student>.Fail("Student not found"));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteStudentById(int id)
    {
        var findExisting =await _studentService.DeleteAsync(id);
        return findExisting ? Ok(ApiResponse<Student>.SuccessMessage("Student deleted successfully")) : NotFound(ApiResponse<Student>.Fail("Student not found"));
    }
}