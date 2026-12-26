using BookShop.Api.Models;
using BookShop.Api.Controllers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using BookShop.Api.Data;
using Microsoft.Extensions.Configuration;

namespace api.Tests;

public class AuthControllerTests
{
    

private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        .Options;
        return new AppDbContext(options);
    }

   private static AuthController CreateController(AppDbContext db)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "a-test-key-that-is-at-least-32-characters-long",
                ["Jwt:Issuer"] = "test",
                ["Jwt:Audience"] = "test",
            })
            .Build();

        return new AuthController(db, new PasswordHasher<User>(), config);
    }
}