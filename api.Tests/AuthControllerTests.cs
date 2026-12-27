using BookShop.Api.Models;
using BookShop.Api.Controllers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using BookShop.Api.Data;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Net;

namespace api.Tests;

public class AuthControllerTests : IClassFixture<ApiFactories>
{
    private readonly ApiFactories _factory;
    public AuthControllerTests(ApiFactories factory) => _factory = factory;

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
                ["Jwt:Key"] = "d485ea26958c1f081aead106c845a5b7a4e6b2df24304e882a83b6883c31f6bd",
                ["Jwt:Issuer"] = "test",
                ["Jwt:Audience"] = "test",
            })
            .Build();

        return new AuthController(db, new PasswordHasher<User>(), config);
    }

    [Fact]
    public async Task Register_New_User()
    {
        var db = CreateDb();
        var controller = CreateController(db);
        var dto = new RegisterUserDto
        {
            Name = "John",
            Email = "john@gmail.com",
            Age = 25,
            Password = "fakepassword"
        };

        var result = await controller.Register(dto);

          Assert.IsAssignableFrom<IActionResult>(result);
        var user = await db.Users.SingleAsync();
        Assert.Equal("john@gmail.com", user.Email);
        Assert.NotEqual("fakepassword", user.PasswordHash);

        }
        
        [Fact]
        public async Task Register_Needs_Email()
    {
        var client = _factory.CreateClient();

        var userInfo = new RegisterUserDto
        {
            Name = "John",
            Age = 35,
            Password = "fakepassword"
        };

        var response = await client.PostAsJsonAsync("/api/register", userInfo);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        

    }
}