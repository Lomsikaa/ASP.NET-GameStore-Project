using System;
using GameStoreFull.Dtos;
using GameStoreFull.Models;

namespace GameStoreFull.Mapping;

public static class GameMapping
{
    public static Game ToGame(this CreateGameDto dto)
    {
        return new Game
        {
            Title = dto.Title,
            GenreId = dto.GenreId,
            Price = dto.Price,
            ReleaseDate = dto.ReleaseDate
        };
    }

    public static Game ToGame(this UpdateGameDto dto)
    {
        return new Game
        {
            Title = dto.Title,
            GenreId = dto.GenreId,
            Price = dto.Price,
            ReleaseDate = dto.ReleaseDate
        };
    }

}
