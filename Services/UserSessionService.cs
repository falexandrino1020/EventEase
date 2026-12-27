namespace EventEase.Services;

public sealed record RegistrationSummary(int EventId, string AttendeeName, string AttendeeEmail);

public sealed class UserSessionService
{
    private readonly List<RegistrationSummary> registrations = [];
    private readonly IReadOnlyList<RegistrationSummary> readOnlyRegistrations;
    private readonly HashSet<string> attendanceKeys = [];

    public UserSessionService()
    {
        readOnlyRegistrations = registrations.AsReadOnly();
    }

    public DateTimeOffset StartedAt { get; } = DateTimeOffset.Now;
    public string? AttendeeName { get; private set; }
    public IReadOnlyList<RegistrationSummary> Registrations => readOnlyRegistrations;
    public int AttendedRegistrationCount => attendanceKeys.Count;

    public event Action? Changed;

    public void Register(int eventId, string attendeeName, string attendeeEmail)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(eventId);

        var trimmedName = attendeeName.Trim();
        var trimmedEmail = attendeeEmail.Trim();
        if (trimmedName.Length == 0)
        {
            throw new ArgumentException("Attendee name is required.", nameof(attendeeName));
        }

        if (trimmedEmail.Length == 0)
        {
            throw new ArgumentException("Attendee email is required.", nameof(attendeeEmail));
        }

        AttendeeName = trimmedName;

        var duplicate = registrations.Any(registration =>
            registration.EventId == eventId &&
            string.Equals(registration.AttendeeEmail, trimmedEmail, StringComparison.OrdinalIgnoreCase));

        if (!duplicate)
        {
            registrations.Add(new RegistrationSummary(eventId, trimmedName, trimmedEmail));
        }

        Changed?.Invoke();
    }

    private static string GetAttendanceKey(int eventId, string attendeeEmail) =>
        $"{eventId}\u001f{attendeeEmail.Trim().ToUpperInvariant()}";

    public bool IsAttending(int eventId, string attendeeEmail) =>
        attendanceKeys.Contains(GetAttendanceKey(eventId, attendeeEmail));

    public void SetAttendance(int eventId, string attendeeEmail, bool attended)
    {
        var key = GetAttendanceKey(eventId, attendeeEmail);
        if (attended)
        {
            attendanceKeys.Add(key);
        }
        else
        {
            attendanceKeys.Remove(key);
        }

        Changed?.Invoke();
    }
}
