using System;
using GameStoreFull.Dtos;
using GameStoreFull.Models;
using GameStoreFull.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameStoreFull.Controllers;

[ApiController]
[Route("[controller]")]

public class GamesController : ControllerBase
{

    private readonly GameServices _service = null!;

    public GamesController(GameServices service)
    {
        _service = service;
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<List<Game>>> GetGames()
    {
        var games = await _service.GetAllGamesAsync();
        return Ok(games);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<ActionResult<Game>> GetGame(int id)
    {
        var game = await _service.GetOneGameAsync(id);
        if(game == null) return NotFound();

        return Ok(game);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<Game>> PostGame(CreateGameDto dto)
    {
        int userId = 0;
        var userIdString = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
        if(userIdString != null)userId = int.Parse(userIdString);

        var game = await _service.CreateGameAsync(dto, userId);

        return Ok(game);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<ActionResult<Game>> PutGame(int id,UpdateGameDto dto)
    {
        int userId = 0;
        var userIdString = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
        if(userIdString != null)userId = int.Parse(userIdString);

        var game = await _service.UpdateGameAsync(id,dto,userId);
        if(game == null) return NotFound("Not In Database Or You Do Not Have The Permission To Change It!");

        return Ok(game);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGame(int id)
    {
        int userId = 0;
        var userIdString = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
        if(userIdString != null)userId = int.Parse(userIdString);

        bool deleted = await _service.DeleteGameAsync(id,userId);
        if(!deleted) return NotFound("Not In Database Or You Do Not Have The Permission To Delete It!");

        return NoContent();
    }

}
