using StudentApi.Services;
using StudentApi.StudentModel;

public class StudentService : IStudentService
{
    public static readonly List<Student> _students = new List<Student>()
     {
        new Student {Id=1 ,CourseId = 1, Name = "Rinshahan"},
        new Student {Id=2 ,CourseId = 2, Name = "Anas"},
        new Student {Id=3 ,CourseId = 2, Name = "Anas"},
        new Student {Id=4 ,CourseId = 2, Name = "Fadi"},
    };
    private readonly object _lock = new();
    private readonly ILogger<StudentService> _logger;

    public StudentService(ILogger<StudentService> logger)
    {
        _logger = logger;
    }
    public Task<IReadOnlyList<Student>> GetAllAsync(int? courseId)
    {
        IEnumerable<Student> students = _students;
        if (courseId is not null)
        {
            students = _students.Where(student => student.CourseId == courseId);
        }

        IReadOnlyList<Student> result = students.Select(Clone).ToList();
        return Task.FromResult(result);
    }

    public Task<Student?> GetByIdAsync(int id)
    {
        var findStudent = _students.FirstOrDefault(student => student.Id == id);
        return Task.FromResult(findStudent is null ? null : Clone(findStudent));
    }

    public Task<Student> CreateAsync(Student studentBody)
    {
        _students.Add(studentBody);
        return Task.FromResult(Clone(studentBody));
    }

    public Task<bool> UpdateAsync(int id, Student studentBody)
    {
        var findStudent = _students.FirstOrDefault(student => student.Id == id);
        if (findStudent is null)
        {
            _logger.LogWarning("Update failed: Student {StudentId} not found", id);
            return Task.FromResult(false);
        }

        findStudent.Id = id;
        findStudent.CourseId = studentBody.CourseId;
        findStudent.Name = studentBody.Name;
        _logger.LogInformation("Student {StudentId} updated", id);
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id)
    {
        var findStudent = _students.FirstOrDefault(student => student.Id == id);
        if (findStudent is null)
        {
            _logger.LogWarning("Delete failed: Student {StudentId} not found", id);
            return Task.FromResult(false);
        }

        _students.Remove(findStudent);
        _logger.LogInformation("Deleted Student : {StudentId}",id);
        return Task.FromResult(true);
    }

    private static Student Clone(Student student) => new()
    {
        Id = student.Id,
        Name = student.Name,
        CourseId = student.CourseId
    };
}