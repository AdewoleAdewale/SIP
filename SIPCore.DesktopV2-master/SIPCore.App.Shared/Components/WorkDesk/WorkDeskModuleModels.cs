using SIPCore.App.Shared.Models;

namespace SIPCore.App.Shared.Components.WorkDesk;

public enum WorkDeskView
{
    Overview,
    Tasks,
    Approvals,
    Team,
    Detail,
    Create,
    Edit,
    Discussion
}

public sealed record WorkDeskStatusChange(string Status);

public sealed record WorkDeskApprovalDecision(
    WorkTaskDto Task,
    bool Approved);

public sealed record WorkDeskChecklistChange(
    WorkTaskChecklistItemDto Item,
    bool IsCompleted);

public sealed record WorkDeskCommentRequest(
    string Body,
    string? ParentCommentId);

public static class WorkDeskRules
{
    public static bool IsSame(
        string? left,
        string? right) =>
        string.Equals(
            left?.Trim(),
            right?.Trim(),
            StringComparison.OrdinalIgnoreCase);

    public static string Normalize(string? value) =>
        (value ?? "")
            .Replace(" ", "")
            .Replace("-", "")
            .Replace("_", "")
            .Trim()
            .ToLowerInvariant();

    public static bool IsNormalized(
        string? left,
        string? right) =>
        IsSame(
            Normalize(left),
            Normalize(right));

    public static bool IsCreator(
        WorkTaskDto task,
        string extension) =>
        IsSame(
            task.CreatedByExtension,
            extension);

    public static bool IsClosed(
        WorkTaskDto task) =>
        IsNormalized(task.Status, "Completed") ||
        IsNormalized(task.Status, "Cancelled");

    public static bool IsAwaitingApproval(
        WorkTaskDto task)
    {
        var status = Normalize(task.Status);

        return status is
            "awaitingapproval" or
            "pendingapproval";
    }

    public static bool CanApprove(
        WorkTaskDto task,
        string extension) =>
        task.RequiresApproval &&
        IsCreator(task, extension) &&
        IsAwaitingApproval(task) &&
        !IsNormalized(task.ApprovalStatus, "Approved") &&
        !IsNormalized(task.ApprovalStatus, "Rejected");

    public static bool CanUseWorkflow(
        WorkTaskDto task) =>
        !IsClosed(task) &&
        !string.IsNullOrWhiteSpace(task.DueDate);

    public static bool CanComplete(
        WorkTaskDto task,
        string extension) =>
        CanUseWorkflow(task) &&
        IsSame(task.TeamLeadExtension, extension);

    public static bool IsOverdue(
        WorkTaskDto task)
    {
        var due = ParseDate(task.DueDate);

        return due.HasValue &&
               due.Value.Date < DateTime.Today &&
               !IsClosed(task);
    }

    public static DateTime? ParseDate(
        string? value) =>
        DateTime.TryParse(
            value,
            out var parsed)
                ? parsed
                : null;

    public static string DueDateText(
        string? value) =>
        ParseDate(value)?.ToString("dd MMM yyyy")
        ?? "Open-ended";

    public static string DateTimeText(
        string? value) =>
        ParseDate(value)?.ToString("dd MMM yyyy, h:mm tt")
        ?? "Not available";

    public static string Preview(
        WorkTaskDto task)
    {
        var value =
            string.IsNullOrWhiteSpace(task.Description)
                ? "No description provided."
                : task.Description.Trim();

        return value.Length > 95
            ? value[..95] + "…"
            : value;
    }

    public static string ContactName(
        ExtensionDto contact) =>
        string.IsNullOrWhiteSpace(contact.Name)
            ? $"Extension {contact.Extension}"
            : contact.Name;

    public static string PersonName(
        string? extension,
        IEnumerable<ExtensionDto> contacts)
    {
        if (string.IsNullOrWhiteSpace(extension))
        {
            return "Not assigned";
        }

        var contact =
            contacts.FirstOrDefault(item =>
                IsSame(
                    item.Extension,
                    extension));

        return contact is null
            ? extension
            : $"{ContactName(contact)} ({extension})";
    }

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

    public static string PriorityCss(
        string? value) =>
        Normalize(value) switch
        {
            "high" => "high",
            "low" => "low",
            _ => "normal"
        };

    public static string StatusCss(
        string? value) =>
        Normalize(value) switch
        {
            "inprogress" => "in-progress",
            "onhold" => "on-hold",
            "completed" => "completed",
            "cancelled" => "cancelled",
            "awaitingapproval" or
            "pendingapproval" => "approval",
            _ => "pending"
        };

    public static string ApprovalCss(
        WorkTaskDto task) =>
        IsNormalized(task.ApprovalStatus, "Approved")
            ? "approved"
            : IsNormalized(task.ApprovalStatus, "Rejected")
                ? "rejected"
                : "approval";

    public static string ApprovalLabel(
        WorkTaskDto task) =>
        string.IsNullOrWhiteSpace(task.ApprovalStatus) ||
        IsNormalized(task.ApprovalStatus, "NotRequired")
            ? "Pending approval"
            : task.ApprovalStatus;

    public static string FileSizeText(
        long bytes)
    {
        if (bytes <= 0)
        {
            return "Unknown size";
        }

        if (bytes < 1024)
        {
            return $"{bytes} B";
        }

        if (bytes < 1024 * 1024)
        {
            return $"{bytes / 1024d:0.#} KB";
        }

        return $"{bytes / 1024d / 1024d:0.#} MB";
    }

    public static string FileIcon(
        string? fileType) =>
        Normalize(fileType) switch
        {
            "jpg" or "jpeg" or "png" => "🖼",
            "pdf" => "📕",
            "doc" or "docx" => "📘",
            "xls" or "xlsx" => "📗",
            "mp3" or "wav" or "aac" or "m4a" => "🎵",
            _ => "📄"
        };
}
