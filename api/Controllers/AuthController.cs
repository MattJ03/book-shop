using System;
using System.Reflection.Metadata;
using System.Runtime.Versioning;
using Microsoft.AspNetCore.Mvc;
using BookShop.Api.Models;
using System.Data;
using System.ComponentModel;
using BookShop.Api.Data;
using Microsoft.AspNetCore.Identity;

namespace BookShop.Api.Controllers; 

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppContextDb _db;
    private readonly IPasswordHasher _hasher;

    public AuthController(AppDbContext db, IPasswordHasher<User> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

[HttpPost("register")]
public async IActionResult Register(RegisterUserDto dto)
    {
        var email = dto.Email.Trim().ToLower();

        if(await _db.Users.AnyAsync(u => u.Email == email))
        {
            return Conflict(new ("Email already being used"));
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

}