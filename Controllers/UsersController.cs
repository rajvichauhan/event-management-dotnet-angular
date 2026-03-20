using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventManagementApi.Data;
using EventManagementApi.Models;

namespace EventManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/users
    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetUsers()
    {
        return await _context.Users.ToListAsync();
    }

    // POST: api/users (legacy — kept for internal use)
    [HttpPost]
    public async Task<ActionResult<User>> CreateUser(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetUsers), new { id = user.Id }, user);
    }

    // POST: api/users/register
    [HttpPost("register")]
    public async Task<ActionResult<object>> Register([FromBody] RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest("Name, email, and password are required.");

        var exists = await _context.Users.AnyAsync(u => u.Email == req.Email);
        if (exists)
            return Conflict("An account with this email already exists.");

        var user = new User
        {
            Name = req.Name,
            Email = req.Email,
            PasswordHash = req.Password  // plain text for local dev
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(new { user.Id, user.Name, user.Email });
    }

    // POST: api/users/login
    [HttpPost("login")]
    public async Task<ActionResult<object>> Login([FromBody] LoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest("Email and password are required.");

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == req.Email && u.PasswordHash == req.Password);

        if (user == null)
            return Unauthorized("Invalid email or password.");

        return Ok(new { user.Id, user.Name, user.Email });
    }
}

public record RegisterRequest(string Name, string Email, string Password);
public record LoginRequest(string Email, string Password);
