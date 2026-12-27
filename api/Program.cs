using BookShop.Api.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using BookShop.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var myAllowSpecficOrigins = "myAllowSpecificOrigins";

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var configuration = new ConfigurationBuilder()
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .Build();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = configuration["JwtSettings:Issuer"],
            ValidAudience = configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:SecretKey"]))
        };
    });

builder.Services.AddCors(options => 
           options.AddPolicy(name: myAllowSpecficOrigins,
           policy =>
           {
               policy.AllowAnyOrigin()
               .AllowAnyHeader()
               .AllowAnyMethod();
           }
           )
           );

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();


var connectionString = builder.Configuration.GetConnectionString("bookshopDB");

builder.Services.AddDbContext<AppDbContext>(options => options.UseMySQL(connectionString!));


var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(myAllowSpecficOrigins); 

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
public partial class Program { }