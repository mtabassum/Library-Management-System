namespace LibraryManagementSystem.Abstractions;

// The one place the app asks "what time is it?" and "what day is it at the
// library?". Moments are saved in UTC; calendar days are worked out in the
// library's time zone.
public sealed class LibraryClock
{
    private readonly TimeProvider _time;
    private readonly TimeZoneInfo _zone;

    public LibraryClock(TimeProvider time, TimeZoneInfo zone)
    {
        _time = time;
        _zone = zone;
    }

    public DateTime UtcNow => _time.GetUtcNow().UtcDateTime;

    public DateOnly Today => ToLibraryDate(UtcNow);

    // The calendar day at the library for a moment that was saved in UTC.
    public DateOnly ToLibraryDate(DateTime utc) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utc, _zone));
}