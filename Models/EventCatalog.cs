namespace EventEase.Models;

public sealed record EventInfo(int Id, string Name, DateTime Date, string Location, string Description);

public static class EventCatalog
{
    private static readonly EventInfo[] EventItems =
    [
        new(
            1,
            "Annual Leadership Summit",
            new DateTime(2026, 6, 18),
            "Chicago, IL",
            "A one-day summit for leaders to share practical strategies and build stronger teams."),
        new(
            2,
            "Community Tech Expo",
            new DateTime(2026, 7, 9),
            "Austin, TX",
            "An expo showcasing community-built technology, workshops, and local innovators.")
    ];

    public static IReadOnlyList<EventInfo> Events => EventItems;

    private static IReadOnlyDictionary<int, EventInfo> EventsById { get; } =
        EventItems.ToDictionary(eventInfo => eventInfo.Id);

    public static EventInfo? Find(int id) =>
        EventsById.TryGetValue(id, out var eventInfo) ? eventInfo : null;
}
