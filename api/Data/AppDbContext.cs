using Microsoft.EntityFrameworkCore;
using BookShop.Api.Models;

namespace BookShop.Api.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users {get; set;}
    public DbSet<Book> Books {get; set;}
}