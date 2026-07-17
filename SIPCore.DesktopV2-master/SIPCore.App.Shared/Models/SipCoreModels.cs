using System.Text.Json.Serialization;

namespace SIPCore.App.Shared.Models;

public record DashboardMetric(string Label, string Value, string Hint);

public sealed class SipSession
{
    public string Extension { get; set; } = "";
    public string Password { get; set; } = "";
    public string Domain { get; set; } = "4.206.202.181";
    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string Status { get; set; } = "Offline";
    public bool Registered { get; set; }
}

public sealed class ApiSuccessResponse { public bool Success { get; set; } public string? Message { get; set; } }
public sealed class SimpleSuccessResponse { public bool Success { get; set; } public string? Message { get; set; } }

public sealed class ExtensionDto
{
    public string Extension { get; set; } = "";
    public string Name { get; set; } = "";
    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = "";
    public string outboundNumber { get; set; } = "";
    public string Status { get; set; } = "";
    public bool IsExternal { get; set; }
    public bool CanCall { get; set; }
    public bool CanMessage { get; set; }
    public bool CanViewPresence { get; set; }
    public bool CanUseWorkDesk { get; set; }
    public bool IsOnline { get; set; }
}

public sealed class PresenceRequest { public string Extension { get; set; } = ""; }
public sealed class ChangePasswordRequest { public string Extension { get; set; } = ""; public string CurrentPassword { get; set; } = ""; public string NewPassword { get; set; } = ""; public string ConfirmPassword { get; set; } = ""; }
public sealed class ChangePasswordResponse { public bool Success { get; set; } public string Message { get; set; } = ""; }
public sealed class FirebaseTokenRequest { public string Extension { get; set; } = ""; public string Token { get; set; } = ""; public string TokenType { get; set; } = "desktop"; public string Platform { get; set; } = "windows"; }

public sealed class SaveChatMessageRequest { public string MessageId { get; set; } = Guid.NewGuid().ToString("N"); public string ConversationId { get; set; } = ""; public string SenderExtension { get; set; } = ""; public string ReceiverExtension { get; set; } = ""; public string Body { get; set; } = ""; public string? Status { get; set; } = "Sent"; public bool IsDeleted { get; set; } public string? Reaction { get; set; } public string? ReplyToId { get; set; } public string? ReplyPreview { get; set; } }
public sealed class RemoteChatMessage { public string MessageId { get; set; } = ""; public string ConversationId { get; set; } = ""; public string SenderExtension { get; set; } = ""; public string ReceiverExtension { get; set; } = ""; public string Body { get; set; } = ""; public string Status { get; set; } = ""; public bool IsDeleted { get; set; } public string? Reaction { get; set; } public string? ReplyToId { get; set; } public string? ReplyPreview { get; set; } public string SentAt { get; set; } = ""; }
public sealed class MessageActionRequest { public string MessageId { get; set; } = ""; }
public sealed class MessageStatusActionRequest { public string MessageId { get; set; } = ""; public string ActorExtension { get; set; } = ""; }
public sealed class ReactionRequest { public string MessageId { get; set; } = ""; public string Reaction { get; set; } = ""; }
public sealed class MediaUploadResponse { public bool Success { get; set; } public string Url { get; set; } = ""; public string FileName { get; set; } = ""; public string? MimeType { get; set; } public int? Duration { get; set; } }

public sealed class WorkDeskDashboardDto { public int Total { get; set; } public int Pending { get; set; } public int InProgress { get; set; } public int OnHold { get; set; } public int Completed { get; set; } public int Cancelled { get; set; } public int Overdue { get; set; } public int PendingApproval { get; set; } }
public sealed class WorkTaskDto { public int CompanyId { get; set; } public string TaskId { get; set; } = ""; public string Title { get; set; } = ""; public string? Description { get; set; } = ""; public string CreatedByExtension { get; set; } = ""; public string Priority { get; set; } = "Normal"; public string Status { get; set; } = "Pending"; public string? DueDate { get; set; } public string CreatedAt { get; set; } = ""; public string UpdatedAt { get; set; } = ""; public string? CompletedAt { get; set; } public bool RequiresApproval { get; set; } public string ApprovalStatus { get; set; } = "NotRequired"; public string TeamLeadExtension { get; set; } = ""; public bool ReportDownloaded { get; set; } public string? ReportDownloadedAt { get; set; } public string? ReportDownloadedByExtension { get; set; } }
public sealed class WorkTaskAssigneeDto { public string ExtensionNumber { get; set; } = ""; public string Status { get; set; } = ""; public bool CanComment { get; set; } = true; public bool CanUploadFiles { get; set; } = true; public bool CanUpdateStatus { get; set; } = true; public bool CanEditTask { get; set; } public bool CanAssignUsers { get; set; } public bool CanCloseTask { get; set; } }
public sealed class WorkTaskCommentDto { public string CommentId { get; set; } = ""; public string TaskId { get; set; } = ""; public string ExtensionNumber { get; set; } = ""; public string Body { get; set; } = ""; public string CreatedAt { get; set; } = ""; public string? ParentCommentId { get; set; } public List<WorkTaskCommentDto> Replies { get; set; } = []; }
public sealed class WorkTaskActivityDto { public string ActorExtension { get; set; } = ""; public string ActivityType { get; set; } = ""; public string ActivityText { get; set; } = ""; public string CreatedAt { get; set; } = ""; }
public sealed class WorkTaskChecklistItemDto { public string ChecklistItemId { get; set; } = ""; public string Title { get; set; } = ""; public string Description { get; set; } = ""; public bool IsCompleted { get; set; } public string CompletedByExtension { get; set; } = ""; public string? CompletedAt { get; set; } public int SortOrder { get; set; } }
public sealed class WorkTaskAttachmentDto { public string AttachmentId { get; set; } = ""; public string FileName { get; set; } = ""; public string FileType { get; set; } = ""; public string FileUrl { get; set; } = ""; public long FileSize { get; set; } public string UploadedByExtension { get; set; } = ""; public string UploadedAt { get; set; } = ""; }
public sealed class WorkTaskWatcherDto { public string ExtensionNumber { get; set; } = ""; public string AddedByExtension { get; set; } = ""; public string AddedAt { get; set; } = ""; public bool IsActive { get; set; } = true; }
public sealed class WorkTaskDetailResponse { public WorkTaskDto Task { get; set; } = new(); public List<WorkTaskAssigneeDto> Assignees { get; set; } = []; public List<WorkTaskCommentDto> Comments { get; set; } = []; public List<WorkTaskActivityDto> Activities { get; set; } = []; public List<WorkTaskChecklistItemDto> Checklist { get; set; } = []; public List<WorkTaskAttachmentDto> Attachments { get; set; } = []; public List<WorkTaskWatcherDto> Watchers { get; set; } = []; }
public sealed class AddWorkTaskCommentRequest { public string ExtensionNumber { get; set; } = ""; public string Body { get; set; } = ""; public string? ParentCommentId { get; set; } }
public sealed class UpdateWorkTaskStatusRequest { public string ExtensionNumber { get; set; } = ""; public string Status { get; set; } = ""; }
public sealed class ApproveTaskRequest { public string ActorExtension { get; set; } = ""; public bool Approved { get; set; } public string Note { get; set; } = ""; }
public sealed class CreateWorkTaskRequest { public string Title { get; set; } = ""; public string Description { get; set; } = ""; public string CreatedByExtension { get; set; } = ""; public List<string> AssignedExtensions { get; set; } = []; public string TeamLeadExtension { get; set; } = ""; public List<string> WatcherExtensions { get; set; } = []; public string Priority { get; set; } = "Normal"; public string? DueDate { get; set; } public bool RequiresApproval { get; set; } public List<CreateWorkTaskChecklistItemRequest> ChecklistItems { get; set; } = []; }
public sealed class UpdateWorkTaskRequest { public string ActorExtension { get; set; } = ""; public string Title { get; set; } = ""; public string Description { get; set; } = ""; public string Priority { get; set; } = "Normal"; public string? DueDate { get; set; } public bool RequiresApproval { get; set; } }
public sealed class CompleteChecklistItemRequest { public string ActorExtension { get; set; } = ""; public bool IsCompleted { get; set; } }
public sealed class WorkTaskAttachmentUploadResponse { public bool Success { get; set; } public WorkTaskAttachmentDto Attachment { get; set; } = new(); public int Pushed { get; set; } }
public sealed class WorkTaskTemplateDto { public int CompanyId { get; set; } public string TemplateId { get; set; } = ""; public string Name { get; set; } = ""; public string Description { get; set; } = ""; public string DefaultPriority { get; set; } = "Normal"; public int DefaultDueInHours { get; set; } = 24; }
public sealed class CreateWorkTaskChecklistItemRequest { public string Title { get; set; } = ""; public string? Description { get; set; } }
public sealed class WorkTaskCreatorDto { public string Id { get; set; } = ""; public string CompanyId { get; set; } = ""; public string ExtensionNumber { get; set; } = ""; public string Role { get; set; } = ""; public bool CanCreateTasks { get; set; } public bool CanApproveOwnCreatedTasks { get; set; } public bool IsActive { get; set; } public string AddedByExtension { get; set; } = ""; public string CreatedAt { get; set; } = ""; }

public sealed class CreateMeetingRequest { public string Title { get; set; } = ""; public string Description { get; set; } = ""; public string CreatedByExtension { get; set; } = ""; public List<string> ParticipantExtensions { get; set; } = []; public string? StartDateTime { get; set; } public string? EndDateTime { get; set; } public bool IsInstant { get; set; } = true; public bool IsRecorded { get; set; } public bool AutoDeleteAfterEnd { get; set; } = true; public int MaxMembers { get; set; } }
public sealed class MeetingActionRequest { public string ActorExtension { get; set; } = ""; }
public sealed class MeetingMemberActionRequest { public string ActorExtension { get; set; } = ""; public string MemberId { get; set; } = ""; }
public sealed class SipCoreMeetingDto { public string MeetingId { get; set; } = ""; public int CompanyId { get; set; } public string CompanyName { get; set; } = ""; public string Title { get; set; } = ""; public string Description { get; set; } = ""; public string ConferenceNumber { get; set; } = ""; public string ModeratorPin { get; set; } = ""; public string ParticipantPin { get; set; } = ""; public string CreatedByExtension { get; set; } = ""; public string Status { get; set; } = ""; public bool IsInstant { get; set; } = true; public bool IsLocked { get; set; } public bool IsRecorded { get; set; } public string? StartDateTime { get; set; } public string? EndDateTime { get; set; } public string CreatedAt { get; set; } = ""; }
public sealed class CreateMeetingResponse { public bool Success { get; set; } public string MeetingId { get; set; } = ""; public string Title { get; set; } = ""; public string ConferenceNumber { get; set; } = ""; public string ModeratorPin { get; set; } = ""; public string ParticipantPin { get; set; } = ""; public string Status { get; set; } = ""; public bool IsInstant { get; set; } = true; public bool IsRecorded { get; set; } public string? StartDateTime { get; set; } public string? EndDateTime { get; set; } public string JoinInstruction { get; set; } = ""; public string? Message { get; set; } }
public sealed class MeetingListResponse { public bool Success { get; set; } public List<SipCoreMeetingDto> Meetings { get; set; } = []; public string? Message { get; set; } }
public sealed class MeetingSingleResponse { public bool Success { get; set; } public SipCoreMeetingDto? Meeting { get; set; } public string? Message { get; set; } }
public sealed class MeetingControlResponse { public bool Success { get; set; } public SipCoreMeetingDto? Meeting { get; set; } public string? Message { get; set; } }
public sealed class MeetingLiveResponse { public bool Success { get; set; } public string MeetingId { get; set; } = ""; public string Title { get; set; } = ""; public string ConferenceNumber { get; set; } = ""; public string Live { get; set; } = ""; public string? Message { get; set; } }

public sealed class EmailComposeAttachment { public string Uri { get; set; } = ""; public string FileName { get; set; } = ""; public string ContentType { get; set; } = ""; public long SizeBytes { get; set; } }

public sealed class MailAccountDto
{
    public long Id { get; set; }

    public int CompanyId { get; set; }

    public string Extension { get; set; } =
        string.Empty;

    public MailProviderType Provider { get; set; }

    public string EmailAddress { get; set; } =
        string.Empty;

    public string DisplayName { get; set; } =
        string.Empty;

    public bool IsDefault { get; set; }

    public bool IsSharedMailbox { get; set; }

    public bool IsActive { get; set; }

    public DateTime? LastSyncAtUtc { get; set; }

    [JsonIgnore]
    public bool IsConnected =>
        IsActive;

    [JsonIgnore]
    public string? LastSyncAt =>
        LastSyncAtUtc?.ToString("O");

    [JsonIgnore]
    public string ProviderDisplayName =>
        Provider switch
        {
            MailProviderType.Microsoft365 =>
                "Microsoft 365",

            MailProviderType.GoogleWorkspace =>
                "Google Workspace",

            MailProviderType.Exchange =>
                "Exchange",

            MailProviderType.ImapSmtp =>
                "IMAP / SMTP",

            _ =>
                "Email"
        };
}

public enum MailProviderType
{
    Microsoft365 = 1,
    GoogleWorkspace = 2,
    Exchange = 3,
    ImapSmtp = 4
}

public sealed class MailFolderDto
{
    public long Id { get; set; }

    public long MailAccountId { get; set; }

    public string Name { get; set; } =
        string.Empty;

    public MailFolderType FolderType { get; set; }

    public int UnreadCount { get; set; }

    public int TotalCount { get; set; }

    public string ProviderFolderId { get; set; } =
        string.Empty;

    public string FullName { get; set; } =
        string.Empty;

    public string? ParentFullName { get; set; }

    public bool CanSelect { get; set; } =
        true;

    public bool CanRename { get; set; }

    public bool CanDelete { get; set; }

    public bool IsSystem { get; set; }

    public DateTime? LastSyncAtUtc { get; set; }

    [JsonIgnore]
    public string? LastSyncAt =>
        LastSyncAtUtc?.ToString("O");

    [JsonIgnore]
    public string FolderDisplayName =>
        !string.IsNullOrWhiteSpace(Name)
            ? Name
            : FolderType switch
            {
                MailFolderType.Inbox =>
                    "Inbox",

                MailFolderType.Sent =>
                    "Sent",

                MailFolderType.Drafts =>
                    "Drafts",

                MailFolderType.Archive =>
                    "Archive",

                MailFolderType.Trash =>
                    "Trash",

                MailFolderType.Spam =>
                    "Spam",

                MailFolderType.Custom =>
                    "Custom",

                _ =>
                    "Folder"
            };
}

public enum MailFolderType
{
    Inbox = 1,
    Sent = 2,
    Drafts = 3,
    Archive = 4,
    Trash = 5,
    Spam = 6,
    Custom = 99
}

public class MailMessageDto { public long Id { get; set; } public long AccountId { get; set; } public string ProviderThreadId { get; set; } = ""; public long MailAccountId { get; set; } public string? ThreadId { get; set; } = ""; public string? Subject { get; set; } = ""; public string? FromName { get; set; } = ""; public string? FromEmail { get; set; } = ""; public List<string> To { get; set; } = []; public List<string> Cc { get; set; } = []; public string? Snippet { get; set; } = ""; public string? BodyPreview { get; set; } = ""; public string? BodyText { get; set; } = ""; public string? BodyHtml { get; set; } = ""; public string? ReceivedAt { get; set; } public string? ReceivedAtUtc { get; set; } public bool IsRead { get; set; } public bool IsStarred { get; set; } public bool HasAttachments { get; set; } public int AttachmentCount { get; set; } }
public sealed class MailMessageDetailDto : MailMessageDto { public string ToJson { get; set; } = "[]"; public string CcJson { get; set; } = "[]"; public List<MailAttachmentDto> Attachments { get; set; } = []; }
public sealed class MailMessagePageDto { public List<MailMessageDto> Messages { get; set; } = []; public int TotalCount { get; set; } public int UnreadCount { get; set; } public int Page { get; set; } = 1; public int PageSize { get; set; } = 30; public bool HasMore { get; set; } }
public sealed class MailAttachmentDto { public long Id { get; set; } public string FileName { get; set; } = ""; public string ContentType { get; set; } = ""; public long SizeBytes { get; set; } public string StorageUrl { get; set; } = ""; }
public sealed class ConnectMailAccountRequest { public int CompanyId { get; set; } public string Extension { get; set; } = ""; public string Provider { get; set; } = "imap"; public string EmailAddress { get; set; } = ""; public string DisplayName { get; set; } = ""; public string Username { get; set; } = ""; public string Password { get; set; } = ""; public string ImapHost { get; set; } = ""; public int ImapPort { get; set; } = 993; public bool UseImapSsl { get; set; } = true; public string SmtpHost { get; set; } = ""; public int SmtpPort { get; set; } = 587; public bool UseSmtpSsl { get; set; } = true; public bool IsDefault { get; set; } = true; }
public sealed class SendMailRequest { public long MailAccountId { get; set; } public string Extension { get; set; } = ""; public List<string> To { get; set; } = []; public List<string> Cc { get; set; } = []; public List<string> Bcc { get; set; } = []; public string Subject { get; set; } = ""; public string BodyHtml { get; set; } = ""; public string BodyText { get; set; } = ""; }
public sealed class ConvertMailToTaskRequest { public int CompanyId { get; set; } public string ActorExtension { get; set; } = ""; public long MailMessageId { get; set; } public List<string> AssignedExtensions { get; set; } = []; public string Priority { get; set; } = "Normal"; public string? DueDate { get; set; } }
public sealed class MailOAuthStartRequest { public int CompanyId { get; set; } public string Extension { get; set; } = ""; public string Provider { get; set; } = ""; }
public sealed class MailOAuthCallbackRequest { public int CompanyId { get; set; } public string Extension { get; set; } = ""; public string Provider { get; set; } = ""; public string Code { get; set; } = ""; public string State { get; set; } = ""; }
public sealed class MailOAuthStartResponse { public string Provider { get; set; } = ""; public string AuthorizationUrl { get; set; } = ""; public string Message { get; set; } = ""; }
public sealed class ReplyMailRequest { public long AccountId { get; set; } public long OriginalMessageId { get; set; } public string Extension { get; set; } = ""; public string BodyHtml { get; set; } = ""; }
public sealed class ForwardMailRequest { public long AccountId { get; set; } public long OriginalMessageId { get; set; } public string Extension { get; set; } = ""; public List<string> To { get; set; } = []; public List<string> Cc { get; set; } = []; public List<string> Bcc { get; set; } = []; public string BodyHtml { get; set; } = ""; }
public sealed class SaveDraftRequest { public long AccountId { get; set; } public string Extension { get; set; } = ""; public string Subject { get; set; } = ""; public List<string> To { get; set; } = []; public List<string> Cc { get; set; } = []; public List<string> Bcc { get; set; } = []; public string BodyHtml { get; set; } = ""; public List<string> Attachments { get; set; } = []; }
public sealed class MoveMailRequest { public string Extension { get; set; } = ""; public long TargetFolderId { get; set; } }
public sealed class EmailAiAnalyzeRequest { public string ThreadId { get; set; } = ""; public List<EmailAiMessageDto> Messages { get; set; } = []; }
public sealed class EmailAiMessageDto { public string From { get; set; } = ""; public string Email { get; set; } = ""; public string Subject { get; set; } = ""; public string Date { get; set; } = ""; public string Body { get; set; } = ""; }
public sealed class EmailAiAnalyzeResponse { public string Summary { get; set; } = ""; public List<string> ActionItems { get; set; } = []; public string SuggestedReply { get; set; } = ""; public bool MeetingDetected { get; set; } public string MeetingTitle { get; set; } = ""; public string MeetingTime { get; set; } = ""; }
public sealed class MediaUploadResult
{
    public bool Success { get; set; }

    public string Url { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    public string MimeType { get; set; } = string.Empty;
}

