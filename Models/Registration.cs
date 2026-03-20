using System.Text.Json.Serialization;

namespace EventManagementApi.Models;

public class Registration
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public int UserId { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [JsonIgnore]
    public Event? Event { get; set; }

    [JsonIgnore]
    public User? User { get; set; }
}
