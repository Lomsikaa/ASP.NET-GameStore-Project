using System;

namespace GameStoreFull.Models;

public class Game
{
    public int Id { get; set; }

    public int CreatorId {get; set;}

    public string Title { get; set; } = null!;

    public int GenreId { get; set; }

    public Genre? Genre { get; set; }

    public decimal Price { get; set; }

    public DateOnly ReleaseDate { get; set; }

}
