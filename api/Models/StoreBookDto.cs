using System.Collections.Generic;

namespace BookShop.Api.Models;

public class StoreBookDto
{
    public String Title {get; set;}
    public String Author {get; set;}
    public String Genre {get; set;}
    public int TotalPages {get; set;}
    
}