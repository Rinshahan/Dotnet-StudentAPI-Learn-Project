using System.ComponentModel.DataAnnotations;
namespace BookApi.Models;

public class Book
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Title is Required")]
    [StringLength(100, MinimumLength = 10, ErrorMessage = "Title must be between 10 and 100 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Title is Required")]
    public string Author { get; set; } = string.Empty;
    [Required]
    [Range(0.01, 10000, ErrorMessage = "Range should from 0.01 to 10000")]

    public decimal Price { get; set; }
}