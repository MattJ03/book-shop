
using System.Data.Common;

namespace BookShop.Api.Models;

public class RegisterUserDto
{
    public String Name {get; set;}
    public String Email {get; set;}
    public int Age {get; set;}
    public String Password {get; set;}
}