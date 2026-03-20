using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventManagementApi.Data;
using EventManagementApi.Models;

namespace EventManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly AppDbContext _context;

    public EventsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/events
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Event>>> GetEvents()
    {
        return await _context.Events.OrderByDescending(e => e.EventDate).ToListAsync();
    }

    // GET: api/events/5
    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetEvent(int id)
    {
        var ev = await _context.Events
            .Include(e => e.Registrations)
            .FirstOrDefaultAsync(e => e.Id == id);
            
        if (ev == null) return NotFound();
        
        return new 
        {
            ev.Id,
            ev.Title,
            ev.Description,
            ev.Location,
            ev.EventDate,
            ev.CreatedByUserId,
            ev.MaxCapacity,
            RegistrationCount = ev.Registrations.Count
        };
    }

    [HttpPost]
    public async Task<ActionResult<Event>> CreateEvent(Event ev)
    {
        if (ev.EventDate < DateTime.Now)
        {
            return BadRequest("Event date cannot be in the past.");
        }

        _context.Events.Add(ev);
        await _context.SaveChangesAsync();

        var registration = new Registration
        {
            EventId = ev.Id,
            UserId = ev.CreatedByUserId,
            RegisteredAt = DateTime.UtcNow
        };

        _context.Registrations.Add(registration);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEvent), new { id = ev.Id }, ev);
    }

    // PUT: api/events/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEvent(int id, [FromBody] Event ev)
    {
        if (id != ev.Id) return BadRequest();

        var existing = await _context.Events.FindAsync(id);
        if (existing == null) return NotFound();

        // Authorization: only the creator can edit
        if (existing.CreatedByUserId != ev.CreatedByUserId) 
            return Forbid("You are not authorized to edit this event.");

        if (ev.EventDate < DateTime.Now)
        {
            return BadRequest("Event date cannot be in the past.");
        }

        existing.Title = ev.Title;
        existing.Description = ev.Description;
        existing.Location = ev.Location;
        existing.EventDate = ev.EventDate;
        existing.MaxCapacity = ev.MaxCapacity;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Events.Any(e => e.Id == id)) return NotFound();
            throw;
        }

        return NoContent();
    }
}
