using System.ComponentModel.DataAnnotations;
namespace StudentApi.StudentModel;

public class Student
{
    public int Id { get; set;}
    [Required(ErrorMessage = "Course Id is Required")]
    public int CourseId { get; set; }
    [Required(ErrorMessage = "Student Name is Required")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "Student Name Length From 4 to 100")]
    public string Name { get; set; } = String.Empty;
}