using SIPCore.App.Shared.Models;

namespace SIPCore.App.Shared.Components.AiReports;

public static class AiReportRules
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

    public static bool IsCompleted(
        WorkTaskDto task) =>
        Normalize(task.Status) is
            "completed" or
            "done" or
            "closed";

    public static bool IsApproved(
        WorkTaskDto task) =>
        Normalize(task.ApprovalStatus) ==
        "approved";

    public static bool IsAwaitingApproval(
        WorkTaskDto task) =>
        task.RequiresApproval &&
        !IsApproved(task) &&
        Normalize(task.Status) is
            "pendingapproval" or
            "awaitingapproval";

    public static bool IsReportReady(
        WorkTaskDto task) =>
        task.RequiresApproval
            ? IsApproved(task)
            : IsCompleted(task);

    public static string EligibilityTitle(
        WorkTaskDto task)
    {
        if (IsReportReady(task))
        {
            return "AI report ready";
        }

        if (task.RequiresApproval)
        {
            return IsAwaitingApproval(task)
                ? "Waiting for approval"
                : "Approval required";
        }

        return "Complete task to unlock report";
    }

    public static string EligibilityDescription(
        WorkTaskDto task)
    {
        if (IsReportReady(task))
        {
            return "This task is eligible for AI PDF report generation.";
        }

        if (task.RequiresApproval)
        {
            return "Approve the completed work before downloading its report.";
        }

        return "The task must be completed before its report becomes available.";
    }

    public static string EligibilityCss(
        WorkTaskDto task)
    {
        if (IsReportReady(task))
        {
            return "ready";
        }

        if (IsAwaitingApproval(task))
        {
            return "approval";
        }

        return "pending";
    }

    public static string StatusCss(
        string? value) =>
        Normalize(value) switch
        {
            "inprogress" => "in-progress",
            "onhold" => "on-hold",
            "completed" or
            "done" or
            "closed" => "completed",
            "pendingapproval" or
            "awaitingapproval" => "approval",
            "cancelled" => "cancelled",
            _ => "pending"
        };

    public static string PriorityCss(
        string? value) =>
        Normalize(value) switch
        {
            "critical" => "critical",
            "high" => "high",
            "low" => "low",
            _ => "normal"
        };

    public static DateTime? ParseDate(
        string? value) =>
        DateTime.TryParse(
            value,
            out var parsed)
                ? parsed
                : null;

    public static string DateText(
        string? value,
        string fallback = "Not specified") =>
        ParseDate(value)?.ToString(
            "dd MMM yyyy")
        ?? fallback;

    public static string UpdatedText(
        WorkTaskDto task) =>
        ParseDate(task.UpdatedAt)
            ?.ToString("dd MMM yyyy, h:mm tt")
        ?? ParseDate(task.CreatedAt)
            ?.ToString("dd MMM yyyy, h:mm tt")
        ?? "Not available";

    public static string Preview(
        WorkTaskDto task)
    {
        var value =
            string.IsNullOrWhiteSpace(task.Description)
                ? "No task description was provided."
                : task.Description.Trim();

        return value.Length > 125
            ? value[..125] + "…"
            : value;
    }

    public static int Progress(
        WorkTaskDto task) =>
        Normalize(task.Status) switch
        {
            "completed" or
            "done" or
            "closed" => 100,

            "pendingapproval" or
            "awaitingapproval" => 90,

            "inprogress" => 60,
            "onhold" => 40,
            "cancelled" => 0,
            _ => 15
        };

    public static string SafeFileName(
        string value)
    {
        var invalid =
            Path.GetInvalidFileNameChars();

        var result =
            new string(
                value.Select(character =>
                        invalid.Contains(character)
                            ? '_'
                            : character)
                    .ToArray());

        return string.IsNullOrWhiteSpace(result)
            ? "SIPCore-AI-Report.pdf"
            : result;
    }
}
