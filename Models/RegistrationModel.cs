using System.ComponentModel.DataAnnotations;

namespace eventEase.Models;

public sealed class RegistrationModel
{
    public int EventId { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    public bool IsAttending { get; set; }
}
