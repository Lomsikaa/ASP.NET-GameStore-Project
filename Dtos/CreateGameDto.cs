using System;

namespace GameStoreFull.Dtos;

public class CreateGameDto
{
    public string Title {get; set;} = null!;
    public int GenreId {get; set;}
    public decimal Price {get; set;} 
     public DateOnly ReleaseDate {get; set;}

}
