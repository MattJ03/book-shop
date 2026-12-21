using System;
using System.Reflection.Metadata;
using System.Runtime.Versioning;
using Microsoft.AspNetCore.Mvc;
using BookShop.Api.Models;
using System.Data;
using System.ComponentModel;
using BookShop.Api.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookShop.Api.Controllers; 

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _hasher;

    public AuthController(AppDbContext db, IPasswordHasher<User> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

[HttpPost("register")]
public async Task <IActionResult> Register(RegisterUserDto dto)
    {
        var email = dto.Email.Trim().ToLower();

        if(await _db.Users.AnyAsync(u => u.Email == email))
        {
            return Conflict(new {message = "Email already being used"});
        }

        var user = new User{
            Name = dto.Name, 
            Email = email,
            Age = dto.Age
        };

        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return StatusCode(201, new {message = "User created"});

    }

    [HttpPost("login")]
    public async Task<IActionResult> Login() 

}