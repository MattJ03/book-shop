using System;
using System.Collections.Generic;


namespace BookShop.Api.Models;
    
public class Book
{
    
public int Id {get; set;}
public String Title {get; set;} = string.Empty;
public String Author {get; set;} = string.Empty;
public String Genre {get; set;} = string.Empty;
public int TotalPages {get; set;} 
public String? CoverImage {get; set;}
public int UserId {get; set;}
public User? User {get; set;}

}

