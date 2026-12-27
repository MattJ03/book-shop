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
    [AllowAnonymous]
    public async Task <IActionResult> BooksIndex()
    {
        
    }

}
   