using SIPCore.App.Shared.Models;

namespace SIPCore.App.Shared.Components.Meetings;

public enum MeetingView
{
    Home,
    Create,
    Detail
}

public enum MeetingMemberAction
{
    Mute,
    Unmute,
    Kick
}

public sealed record MeetingMemberCommand(
    string MemberId,
    MeetingMemberAction Action);

public static class MeetingRules
{
    public static bool IsSame(
        string? left,
        string? right) =>
        string.Equals(
            left?.Trim(),
            right?.Trim(),
            StringComparison.OrdinalIgnoreCase);

    public static string Normalize(
        string? value) =>
        (value ?? "")
            .Replace(" ", "")
            .Replace("-", "")
            .Replace("_", "")
            .Trim()
            .ToLowerInvariant();

    public static bool IsLive(
        SipCoreMeetingDto? meeting) =>
        meeting is not null &&
        Normalize(meeting.Status) is
            "live" or
            "active" or
            "inprogress";

    public static bool IsEnded(
        SipCoreMeetingDto meeting) =>
        Normalize(meeting.Status) is
            "ended" or
            "expired" or
            "cancelled";

    public static bool IsScheduled(
        SipCoreMeetingDto meeting) =>
        !IsLive(meeting) &&
        !IsEnded(meeting);

    public static int SortRank(
        SipCoreMeetingDto meeting)
    {
        if (IsLive(meeting))
        {
            return 0;
        }

        if (IsScheduled(meeting))
        {
            return 1;
        }

        return 2;
    }

    public static DateTime? ParseDate(
        string? value) =>
        DateTime.TryParse(
            value,
            out var parsed)
                ? parsed
                : null;

    public static string DateTimeText(
        string? value,
        string fallback = "Not scheduled") =>
        ParseDate(value)?.ToString(
            "ddd, dd MMM yyyy • h:mm tt")
        ?? fallback;

    public static string StatusText(
        string? status) =>
        string.IsNullOrWhiteSpace(status)
            ? "Scheduled"
            : status.Trim();

    public static string StatusCss(
        string? status) =>
        Normalize(status) switch
        {
            "live" or
            "active" or
            "inprogress" => "live",

            "ended" or
            "expired" => "ended",

            "cancelled" => "cancelled",

            _ => "scheduled"
        };

    public static string MeetingTitle(
        SipCoreMeetingDto meeting) =>
        string.IsNullOrWhiteSpace(meeting.Title)
            ? "SIPCore Meeting"
            : meeting.Title;

    public static string Initials(
        string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "SC";
        }

        var parts =
            value.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries);

        return string.Concat(
            parts
                .Take(2)
                .Select(part =>
                    char.ToUpperInvariant(part[0])));
    }

    public static string ContactName(
        ExtensionDto contact) =>
        string.IsNullOrWhiteSpace(contact.Name)
            ? $"Extension {contact.Extension}"
            : contact.Name;

    public static string DurationText(
        SipCoreMeetingDto meeting)
    {
        var start =
            ParseDate(meeting.StartDateTime)
            ?? ParseDate(meeting.CreatedAt);

        var end =
            ParseDate(meeting.EndDateTime);

        if (!start.HasValue)
        {
            return "Duration unavailable";
        }

        if (!end.HasValue &&
            IsLive(meeting))
        {
            end = DateTime.Now;
        }

        if (!end.HasValue)
        {
            return meeting.IsInstant
                ? "Instant meeting"
                : "Scheduled meeting";
        }

        var duration =
            end.Value - start.Value;

        if (duration.TotalMinutes < 1)
        {
            return "Less than a minute";
        }

        if (duration.TotalHours >= 1)
        {
            return $"{(int)duration.TotalHours}h {duration.Minutes}m";
        }

        return $"{duration.Minutes} min";
    }
}
