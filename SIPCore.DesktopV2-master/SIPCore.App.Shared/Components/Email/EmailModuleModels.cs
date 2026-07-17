using SIPCore.App.Shared.Models;

namespace SIPCore.App.Shared.Components.Email;

public enum EmailView
{
    Accounts,
    Connect,
    Mailbox,
    Message,
    Compose
}

public enum EmailComposeMode
{
    New,
    Reply,
    ReplyAll,
    Forward
}

public sealed class EmailComposeRequest
{
    public EmailComposeMode Mode { get; set; }
    public long AccountId { get; set; }
    public long SourceMessageId { get; set; }
    public List<string> To { get; set; } = [];
    public List<string> Cc { get; set; } = [];
    public List<string> Bcc { get; set; } = [];
    public string Subject { get; set; } = "";
    public string BodyHtml { get; set; } = "";
    public string BodyText { get; set; } = "";
}

public static class EmailRules
{
    public static string AccountLabel(
        MailAccountDto account) =>
        string.IsNullOrWhiteSpace(account.DisplayName)
            ? account.EmailAddress
            : account.DisplayName;

    public static string FolderIcon(
        MailFolderDto folder)
    {
        var value =
            (folder.FolderType + " " + folder.Name)
                .ToLowerInvariant();

        if (value.Contains("inbox")) return "✉";
        if (value.Contains("sent")) return "➤";
        if (value.Contains("draft")) return "📝";
        if (value.Contains("trash") || value.Contains("deleted")) return "🗑";
        if (value.Contains("spam") || value.Contains("junk")) return "!";
        if (value.Contains("archive")) return "▣";
        return "▤";
    }

    public static string MessageSender(
        MailMessageDto message) =>
        !string.IsNullOrWhiteSpace(message.FromName)
            ? message.FromName
            : !string.IsNullOrWhiteSpace(message.FromEmail)
                ? message.FromEmail
                : "Unknown sender";

    public static string MessageSubject(
        MailMessageDto message) =>
        string.IsNullOrWhiteSpace(message.Subject)
            ? "(No subject)"
            : message.Subject;

    public static string MessagePreview(
        MailMessageDto message)
    {
        var value =
            !string.IsNullOrWhiteSpace(message.Snippet)
                ? message.Snippet
                : message.BodyPreview ?? "";

        value =
            value.Replace("\r", " ")
                 .Replace("\n", " ")
                 .Trim();

        return value.Length > 130
            ? value[..130] + "…"
            : value;
    }

    public static DateTime? ParseDate(
        string? value) =>
        DateTime.TryParse(value, out var parsed)
            ? parsed
            : null;

    public static string MessageDate(
        MailMessageDto message)
    {
        var date =
            ParseDate(message.ReceivedAtUtc)
            ?? ParseDate(message.ReceivedAt);

        if (!date.HasValue)
        {
            return "";
        }

        if (date.Value.Date == DateTime.Today)
        {
            return date.Value.ToString("h:mm tt");
        }

        if (date.Value.Year == DateTime.Today.Year)
        {
            return date.Value.ToString("dd MMM");
        }

        return date.Value.ToString("dd MMM yyyy");
    }

    public static string Initials(
        string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "EM";
        }

        var parts =
            value.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries);

        return string.Concat(
            parts.Take(2)
                 .Select(part =>
                     char.ToUpperInvariant(part[0])));
    }

    public static List<string> ParseRecipients(
        string value) =>
        value.Split(
                [',', ';', ' ', '\r', '\n'],
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries)
             .Distinct(StringComparer.OrdinalIgnoreCase)
             .ToList();

    public static string FileSize(long bytes)
    {
        if (bytes <= 0) return "Unknown size";
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024d:0.#} KB";
        return $"{bytes / 1024d / 1024d:0.#} MB";
    }
}
