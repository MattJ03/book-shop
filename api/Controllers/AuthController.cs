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
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using Microsoft.Win32.SafeHandles;
using System.IdentityModel.Tokens.Jwt;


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
    public async Task <IActionResult> Login(LoginUserDto dto)
    {
        var email = dto.Email.Trim().ToLower();

      var user = _db.Users.FindOrDefaultAsync(u => u.Email == email); 
      if(user is null)
        {
            return Unauthorized(new {message = "invalid credentials"});
        }

        var verifiedPassword = _hasher.VerifyHashedPassword(user, user.Password, dto.Password);

        if(verifiedPassword == false)
        {
            return Unauthorized(new {message = "invalid credentials"});
        }

        var token = GenerateJwtToken(dto.Email);
        return Ok(AccessToken = new JwtSecurityTokenHandler().WriteToken(token));
    } 


    private JwtSecurityToken GenerateJwtToken(String userName)
    {
        var claims = new List<Claim> {

        new Claim(ClaimTypes.Name, userName),
        
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["JwtSettings:Issuer"],
            audience: _configuration["JwtSettings:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(4),
             signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"])),
                SecurityAlgorithms.HmacSha256)
        );

        return token;
    }

}