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
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Org.BouncyCastle.Bcpg;
using Microsoft.AspNetCore.Authorization;


namespace BookShop.Api.Controllers; 

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _hasher;
    private readonly IConfiguration _configuration;

    public AuthController(AppDbContext db, IPasswordHasher<User> hasher, IConfiguration configuration)
    {
        _db = db;
        _hasher = hasher;
        _configuration = configuration;
        
    }

[HttpPost("/api/register")]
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

        return StatusCode(201, new {message = "User created", user = new  { user.Id, user.Name, user.Age, user.Email }});

    }

    [HttpPost("/api/login")]
    public async Task <IActionResult> Login(LoginUserDto dto)
    {
        var email = dto.Email.Trim().ToLower();

      var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email); 
      if(user is null)
        {
            return Unauthorized(new {message = "invalid credentials"});
        }

        var verifiedPassword = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

        if(verifiedPassword == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new {message = "invalid credentials"});
        }

        var token = GenerateJwtToken(dto.Email, user.Id);
        return Ok(new {AccessToken = new JwtSecurityTokenHandler().WriteToken(token), user = new { user.Id, user.Name, user.Age, user.Email}});
    } 

    [Authorize]
    [HttpGet("/api/me")]
    public async Task<IActionResult> Me()
    {
        var currentUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(!int.TryParse(currentUser, out var userId)) {
            return Unauthorized(new {message = "not logged in"});
        }

       var user = await _db.Users.Where(u => u.Id == userId)
                                 .Select(u => new {u.Id, u.Name, u.Email, u.Age})
                                  .FirstOrDefaultAsync();
                                  if(user is null)
        {
            return NotFound(new {message = "user not found"});
        }

        return Ok(new {message = "current user details", user});

    }


    private JwtSecurityToken GenerateJwtToken(String userName, int userId)
    {
        var claims = new List<Claim> {

        new Claim(ClaimTypes.Name, userName),
        new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
        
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