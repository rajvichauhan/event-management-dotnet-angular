using System.Text.Json.Serialization;

namespace EventManagementApi.Models;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public int CreatedByUserId { get; set; }
    public int? MaxCapacity { get; set; }

    // Navigation properties
    [JsonIgnore]
    public User? CreatedBy { get; set; }

    [JsonIgnore]
    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
