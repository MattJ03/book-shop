using Microsoft.EntityFrameworkCore;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using BookShop.Api.Models;
using Microsoft.AspNetCore.Authorization;
using BookShop.Api.Data;
using System.Security.Claims;

namespace BookShop.Api.Controllers;
[ApiController]
[Authorize]
[Route("/api/[controller]")]
public class BookController : ControllerBase
{
    
    private readonly AppDbContext _db;

    public BookController(AppDbContext db)
    {
        _db = db;
    }
    [HttpGet("/api/booksIndex")]
    [AllowAnonymous]
    public async Task<IActionResult> BooksIndex()
    {
        var books = await _db.Books.Select(b =>  new {b.Id, b.Title, b.Author, b.Genre, b.TotalPages}).ToListAsync();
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
    public async Task<IActionResult> deleteBook(int id)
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

}
   