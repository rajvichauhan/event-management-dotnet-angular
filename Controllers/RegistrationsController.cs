using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventManagementApi.Data;
using EventManagementApi.Models;

namespace EventManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegistrationsController : ControllerBase
{
    private readonly AppDbContext _context;

    public RegistrationsController(AppDbContext context)
    {
        _context = context;
    }

    // POST: api/registrations
    [HttpPost]
    public async Task<ActionResult<Registration>> Register(Registration registration)
    {
        // Check if event exists and get its capacity
        var ev = await _context.Events
            .Include(e => e.Registrations)
            .FirstOrDefaultAsync(e => e.Id == registration.EventId);

        if (ev == null) return NotFound("Event not found.");

        // Check if already registered
        var exists = ev.Registrations.Any(r => r.UserId == registration.UserId);
        if (exists)
            return BadRequest("User is already registered for this event.");

        // Check capacity
        if (ev.MaxCapacity.HasValue && ev.Registrations.Count >= ev.MaxCapacity.Value)
            return Conflict("This event has reached its maximum capacity.");

        registration.RegisteredAt = DateTime.UtcNow;
        _context.Registrations.Add(registration);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUserRegistrations), new { userId = registration.UserId }, registration);
    }

    // GET: api/registrations/user/5
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<object>>> GetUserRegistrations(int userId)
    {
        var registrations = await _context.Registrations
            .Where(r => r.UserId == userId)
            .Include(r => r.Event)
            .Select(r => new
            {
                r.Id,
                r.EventId,
                r.UserId,
                r.RegisteredAt,
                EventTitle = r.Event!.Title,
                EventDate = r.Event.EventDate,
                EventLocation = r.Event.Location
            })
            .ToListAsync();

        return Ok(registrations);
    }

    // DELETE: api/registrations/event/5/user/10
    [HttpDelete("event/{eventId}/user/{userId}")]
    public async Task<IActionResult> Unregister(int eventId, int userId)
    {
        var registration = await _context.Registrations
            .FirstOrDefaultAsync(r => r.EventId == eventId && r.UserId == userId);

        if (registration == null) return NotFound("Registration not found.");

        _context.Registrations.Remove(registration);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
