using System.ComponentModel.DataAnnotations;

namespace eventEase.Models;

public sealed class EventModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; } = DateTime.Today;

    [Required]
    [StringLength(120)]
    public string Location { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    public EventModel Copy() => new()
    {
        Id = Id,
        Title = Title,
        Date = Date,
        Location = Location,
        Description = Description
    };
}
