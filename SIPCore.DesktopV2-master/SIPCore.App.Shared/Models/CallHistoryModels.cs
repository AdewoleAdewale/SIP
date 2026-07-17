namespace SIPCore.App.Shared.Models;

public sealed class CallHistoryItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string Number { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public DateTimeOffset StartedAt { get; set; }

    public DateTimeOffset EndedAt { get; set; }

    public bool IsIncoming { get; set; }

    public bool IsMissed { get; set; }

    public int DurationSeconds { get; set; }

    public string FinalState { get; set; } = string.Empty;
}