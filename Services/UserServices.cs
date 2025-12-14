using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GameStoreFull.Data;
using GameStoreFull.Dtos;
using GameStoreFull.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;

namespace GameStoreFull.Services;

public class UserServices
{

    private readonly Database _db;
    private readonly IConfiguration _configuration;

    public UserServices(Database db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Username),
            new Claim("id", user.Id.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(int.Parse(_configuration["Jwt:ExpireMinutes"]!)),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<bool> RegisterUserAsync(RegisterDto dto)
    {
        if(await _db.Users.AnyAsync(u => u.Username == dto.Username))
            return false;

        User NewUser = dto.ToUser();
        NewUser.PassHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        
        _db.Users.Add(NewUser);
        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<string> LoginUserAsync(LoginDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
        if(user == null)
            return null!;

        bool verify = BCrypt.Net.BCrypt.Verify(dto.Password, user.PassHash);
        if(!verify) return null!;

        return GenerateJwtToken(user);
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _db.Users.ToListAsync();
    }

    public async Task<User?> GetUserAsync(int id)
    {
        return await _db.Users.FindAsync(id);
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if(user == null) return false;

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();

        return true;
    }

}
