using Microsoft.EntityFrameworkCore;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using BookShop.Api.Models;
using Microsoft.AspNetCore.Authorization;
using BookShop.Api.Data;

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
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> BooksIndex()
    {
        var books = await _db.Books.Select(b =>  new {b.Id, b.Title, b.Author, b.Genre, b.TotalPages}).ToListAsync();
        return Ok(new { message = "books found", books});
    }

}
   