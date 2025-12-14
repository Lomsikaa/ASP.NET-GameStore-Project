using System;
using GameStoreFull.Dtos;
using GameStoreFull.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameStoreFull.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserServices _service = null!;

    public UsersController(UserServices service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser(RegisterDto dto)
    {
        if(!await _service.RegisterUserAsync(dto))
            return BadRequest("Something Went Wrong!");

        return Ok("User Registered!");
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginUser(LoginDto dto)
    {
        var token = await _service.LoginUserAsync(dto);
        if(token == null) return BadRequest("Invalid Credentials");

        return Ok(new {Token = token});
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<List<User>>> GetAllUsers()
    {
        int userId = 0;
        var userIdString = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
        if(userIdString != null)userId = int.Parse(userIdString);
        if(userId != 2) return BadRequest("Admin Privilages Needed!");

        var AllGames = await _service.GetAllUsersAsync();
        return Ok(AllGames);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetUser(int id)
    {
        var user = await _service.GetUserAsync(id);
        if(user == null) 
            return NotFound();
        
        return Ok(user);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<ActionResult<bool>> DeleteUser(int id)
    {
        int requestId = 0;
        var requestIdString = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
        if(requestIdString != null) requestId = int.Parse(requestIdString);

        if(requestId == id || requestId == 2)
        {
            bool deleted = await _service.DeleteUserAsync(id);
        if(!deleted)
            return NotFound();

        return NoContent();
        }

        return BadRequest($"You Don't Have The Permission To Delete Other Users");
    }


}
