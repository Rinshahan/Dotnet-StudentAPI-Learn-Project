using StudentApi.StudentModel;

namespace StudentApi.Services;

public interface IStudentService
{
    Task<IReadOnlyList<Student>> GetAllAsync(int? courseId);
    Task<Student?> GetByIdAsync(int id);
    Task<Student> CreateAsync(Student student);
    Task<bool> UpdateAsync(int id, Student student);
    Task<bool> DeleteAsync(int id);
}