using System;
using GameStoreFull.Data;
using GameStoreFull.Dtos;
using GameStoreFull.Mapping;
using GameStoreFull.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStoreFull.Services;

public class GameServices
{
    private readonly Database _db;

    public GameServices(Database db)
    {
        _db = db;
    }

    public async Task<List<Game>> GetAllGamesAsync()
    {
        return await _db.Games.Include(g => g.Genre).ToListAsync();
    }

    public async Task<Game?> GetOneGameAsync(int id)
    {
        return await _db.Games.Include(g => g.Genre)
                                .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<Game> CreateGameAsync(CreateGameDto dto,int creatorId)
    {
        Game newgame = dto.ToGame();
        newgame.Genre = await _db.Genres.FindAsync(newgame.GenreId);
        newgame.CreatorId = creatorId;

        _db.Add(newgame);
        await _db.SaveChangesAsync();
        return newgame;
    }

    public async Task<Game?> UpdateGameAsync(int id,UpdateGameDto game,int userId)
    {
        var existingGame = await _db.Games.FindAsync(id);
        if(existingGame == null) return null;

        if(existingGame.CreatorId == userId || userId == 2)
        {
            existingGame.Title = game.Title;
            existingGame.GenreId = game.GenreId;
            existingGame.Genre = await _db.Genres.FindAsync(game.GenreId);
            existingGame.Price = game.Price;
            existingGame.ReleaseDate = game.ReleaseDate;

            await _db.SaveChangesAsync();
            return existingGame;   
        }

        return null;
    }

    public async Task<bool> DeleteGameAsync(int id,int userId)
    {
        var game = await _db.Games.FindAsync(id);
        if(game == null) return false;

        if(game.CreatorId == userId || userId == 2)
        {
            _db.Games.Remove(game);
        await _db.SaveChangesAsync();

        return true;
        }

        return false;
    }

}
