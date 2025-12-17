using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using phonebook_back.Data;
using phonebook_back.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace phonebook_back.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly PhonebookContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(PhonebookContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto request)
    {
        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            return BadRequest("Username taken");

        string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User
        {
            Username = request.Username,
            PasswordHash = passwordHash,
            Role = "User"
        };
        
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return Ok("User registered");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
        if (user == null) return BadRequest("User not found");
        
        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
             return BadRequest("Wrong password");

        string token = CreateToken(user);
        return Ok(new { token, user = new { id = user.Id, username = user.Username, role = user.Role } });
    }
    
    [HttpPost("login-anonymous")]
    public async Task<IActionResult> LoginAnonymous()
    {
        var username = "anon_" + Guid.NewGuid().ToString();
        var user = new User
        {
            Username = username,
            Role = "Anonymous"
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        
        string token = CreateToken(user);
        return Ok(new { token, user = new { id = user.Id, username = user.Username, role = user.Role } });
    }

    private string CreateToken(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        // Use a key from config or fallback (Development only!)
        var keyVal = _configuration.GetSection("AppSettings:Token").Value ?? "this is a very secure key that is long enough for hmac sha512 algorithm to work correctly without issues";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyVal));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddDays(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
