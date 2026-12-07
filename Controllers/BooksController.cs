using BookApi.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private static readonly List<Book> _books = new()
    {
        new Book { Id = 1, Title = "Clean Code", Author = "Robert Martin", Price = 35.5m },
        new Book { Id = 2, Title = "The Pragmatic Programmer", Author = "Hunt & Thomas", Price = 40m }
    };
    private static int _nextId = 3;

    [HttpGet]
    public IActionResult GetAllBooks([FromQuery] string? searchQuery)
    {
        return Ok(ApiResponse<List<Book>>.Ok(_books.ToList(), "Books retrieved successfully"));
    }

    [HttpGet("{id:int}")]
    public IActionResult GetBookById(int id)
    {
        var book = _books.FirstOrDefault(book => book.Id == id);
        if (book is not null)
        {
            return Ok(ApiResponse<Book>.Ok(book, "Book retrieved successfully"));
        }
        else
        {
            return NotFound(ApiResponse<string>.Fail("Book not found"));
        }
    }

    [HttpPost]
    public ActionResult Create([FromBody] Book book)
    {
        book.Id = _nextId++;
        _books.Add(book);
        return StatusCode(201, ApiResponse<Book>.Ok(book, "Book Created Successfully"));
    }

    [HttpPut("{id:int}")]
    public ActionResult UpdateBookById(int id, [FromBody] Book book)
    {
        var bookToUpdate = _books.FirstOrDefault(book => book.Id == id);
        if (bookToUpdate is null)
        {
            return NotFound();
        }

        bookToUpdate.Author = book.Author;
        bookToUpdate.Price = book.Price;
        bookToUpdate.Title = book.Title;
        foreach (var item in _books)
        {
            Console.WriteLine(item.Title);
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public ActionResult DeleteBookById(int id)
    {
        var bookToDelete = _books.FirstOrDefault(book => book.Id == id);
        if (bookToDelete is null)
        {
            return NotFound();
        }
        Console.WriteLine(bookToDelete);
        _books.Remove(bookToDelete);
        return Ok(ApiResponse<string>.SuccessMessage("Book Deleted Successfully"));
    }
}