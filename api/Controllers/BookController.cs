using Microsoft.EntityFrameworkCore;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using BookShop.Api.Models;
using Microsoft.AspNetCore.Authorization;
using BookShop.Api.Data;
using System.Security.Claims;
using Microsoft.Extensions.FileProviders;




namespace BookShop.Api.Controllers;

[ApiController]
[Authorize]
[Route("/api/[controller]")]
public class BookController : ControllerBase
{
    
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public BookController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }
    [HttpGet("/api/booksIndex")]
    [AllowAnonymous]
    public async Task<IActionResult> BooksIndex()
    {
        var books = await _db.Books.Select(b =>  new {b.Id, b.Title, b.Author, b.Genre, b.TotalPages, coverUrl = b.CoverImage == null ? null : "/uploads/" + b.CoverImage}).ToListAsync();
        if(books.Count() <= 0)
        {
            return Ok(new {message = "0 books listed", books});
        }

        var booksCount = books.Count;


        return Ok(new { message = "books found", books, booksCount});
    }


    [HttpPost("/api/storeBook")]
    public async Task<IActionResult> StoreBook(StoreBookDto dto) 
    {

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if(userIdClaim == null)
        {
            return Unauthorized(new {message = "unauthorized user"});
        }
            var userId = int.Parse(userIdClaim.Value);


        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            Genre = dto.Genre,
            TotalPages = dto.TotalPages,
            UserId = userId,
        };

        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        return Ok(new {message = "Book posted", book});

    }

    [HttpDelete("/api/deleteBook/{id:int}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(!int.TryParse(userIdValue, out var currentUserId))
        {
            return Unauthorized(new {message = "unauthorised user"});
        }

        var selectedBook = await _db.Books.FindAsync(id);
        if(selectedBook is null)
        {
            return NotFound(new {message = "book not found"});
        }
        if(currentUserId != selectedBook.UserId)
        {
            return Unauthorized(new {message = "you cannot delete this book"});
        }

        _db.Books.Remove(selectedBook);
        await _db.SaveChangesAsync();

        return Ok(new {message = "book deleted successfully"});
    }

    [HttpGet("/api/myListings")]
    public async Task<IActionResult> MyListings()
    {
        var currentUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(!int.TryParse(currentUser, out var userId))
        {
            return Unauthorized(new {message = "unauthroised user"});
        }

        var books = await _db.Books.Where(b => b.UserId == userId)
                                     .Select(b => new {b.Id, b.Title, b.Author, b.Genre, b.TotalPages})
                                    .ToListAsync();
                                    
        var booksCount = books.Count();

                if(books is null)
        {
            return NotFound(new {message = "no books posted", books, booksCount});
        }

        return Ok(new {message = "books returned", books, booksCount});
    }

[HttpPost("/api/books/{id:int}/cover")]
[RequestSizeLimit(2 * 1024 * 1024)]
    public async Task<IActionResult> UploadBookImage(int id, IFormFile file)
    {

        var currentUsedId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(currentUsedId, out var userId))
        {
            return Unauthorized(new {message = "Unauthorised user"});
        }

        var book = await _db.Books.FindAsync(id);

        if(book is null)
        {
            return NotFound(new {message = "Book not found"});
        }
        if(book.UserId != userId)
        {
            return Unauthorized(new {message = "unable to customise this book"});
        }

        const long maxBytes = 2 * 1024 * 1024;
        if(file == null || file.Length == 0)
        {
            return BadRequest(new {message = "No file provided"});
        }

        if(file.Length > maxBytes)
        {
            return StatusCode(StatusCodes.Status413PayloadTooLarge, "File exceeds 2 MB.");
            }

    await using var stream = file.OpenReadStream();
    var header = new byte[8];
    var read = await stream.ReadAsync(header, 0, header.Length);
    stream.Position = 0;


    var isJpg = read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
    var isPng = read >= 8 && header.SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });

    if (!isJpg && !isPng)
        return BadRequest(new { message = "Only JPG or PNG images are allowed" });

    var fileName = $"{Guid.NewGuid()}{(isPng ? ".png" : ".jpg")}";
    var folder = Path.Combine(_env.ContentRootPath, "uploads");
    Directory.CreateDirectory(folder);

    await using (var fs = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
    {
        await stream.CopyToAsync(fs);
    }

    if (book.CoverImage is not null)
    {
        var old = Path.Combine(folder, book.CoverImage);
        if (System.IO.File.Exists(old)) System.IO.File.Delete(old);
    }

    book.CoverImage = fileName;
    await _db.SaveChangesAsync();

    return Ok(new { message = "cover uploaded", coverUrl = $"/uploads/{fileName}" });

    }

}
   