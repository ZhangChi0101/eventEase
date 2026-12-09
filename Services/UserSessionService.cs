using eventEase.Models;

namespace eventEase.Services;

public sealed class UserSessionService
{
    private readonly List<EventModel> _events =
    [
        new()
        {
            Id = 1,
            Title = "Community Garden Workshop",
            Date = DateTime.Today.AddDays(7),
            Location = "Riverside Community Garden",
            Description = "Learn practical ways to grow food and native plants in your neighborhood."
        },
        new()
        {
            Id = 2,
            Title = "Indie Film Night",
            Date = DateTime.Today.AddDays(14),
            Location = "The Lantern Cinema",
            Description = "A relaxed evening of independent short films and conversation with local filmmakers."
        },
        new()
        {
            Id = 3,
            Title = "Spring Makers Market",
            Date = DateTime.Today.AddDays(21),
            Location = "Old Town Hall",
            Description = "Meet local makers and discover handmade goods, art, and food."
        }
    ];

    private readonly Dictionary<int, List<RegistrationModel>> _registrations = [];

    public IReadOnlyList<EventModel> GetEvents() => _events;

    public EventModel? GetEvent(int eventId) =>
        _events.FirstOrDefault(item => item.Id == eventId);

    public void UpdateEvent(EventModel updatedEvent)
    {
        var existing = GetEvent(updatedEvent.Id);
        if (existing is null)
        {
            return;
        }

        existing.Title = updatedEvent.Title;
        existing.Date = updatedEvent.Date;
        existing.Location = updatedEvent.Location;
        existing.Description = updatedEvent.Description;
    }

    public bool Register(int eventId, RegistrationModel registration)
    {
        if (GetEvent(eventId) is null)
        {
            return false;
        }

        if (!_registrations.TryGetValue(eventId, out var attendees))
        {
            attendees = [];
            _registrations[eventId] = attendees;
        }

        if (attendees.Any(attendee =>
                string.Equals(attendee.Email, registration.Email, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        attendees.Add(new RegistrationModel
        {
            EventId = eventId,
            FullName = registration.FullName,
            Email = registration.Email
        });
        return true;
    }

    public IReadOnlyList<RegistrationModel> GetRegistrations(int eventId) =>
        _registrations.TryGetValue(eventId, out var attendees)
            ? attendees
            : Array.Empty<RegistrationModel>();

    public void ToggleAttendance(RegistrationModel registration) =>
        registration.IsAttending = !registration.IsAttending;
}
