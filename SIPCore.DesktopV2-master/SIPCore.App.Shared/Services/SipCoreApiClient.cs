using Microsoft.AspNetCore.Components.Forms;
using SIPCore.App.Shared.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace SIPCore.App.Shared.Services;

public sealed class SipCoreApiClient
{
    private readonly HttpClient _http;
    private readonly AppState _state;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public SipCoreApiClient(HttpClient http, AppState state)
    {
        _http = http;
        _state = state;
        if (_http.BaseAddress is null) _http.BaseAddress = new Uri("https://softworks-us.org/");
        _http.Timeout = TimeSpan.FromSeconds(45);
    }

    private async Task<T> GetAsync<T>(string url, CancellationToken ct = default)
    {
        using var res = await _http.GetAsync(url, ct);
        await EnsureSuccess(res);
        return await res.Content.ReadFromJsonAsync<T>(JsonOptions, ct) ?? Activator.CreateInstance<T>();
    }

    private async Task<T> PostAsync<T>(string url, object? body = null, CancellationToken ct = default)
    {
        using var res = await _http.PostAsJsonAsync(url, body ?? new { }, JsonOptions, ct);
        await EnsureSuccess(res);
        return await res.Content.ReadFromJsonAsync<T>(JsonOptions, ct) ?? Activator.CreateInstance<T>();
    }

    private async Task PostAsync(string url, object? body = null, CancellationToken ct = default)
    {
        using var res = await _http.PostAsJsonAsync(url, body ?? new { }, JsonOptions, ct);
        await EnsureSuccess(res);
    }

    private static async Task EnsureSuccess(HttpResponseMessage res)
    {
        if (res.IsSuccessStatusCode) return;
        var text = await res.Content.ReadAsStringAsync();
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(text) ? $"Request failed: {(int)res.StatusCode}" : text);
    }

    private static string E(string value) => Uri.EscapeDataString(value ?? "");

    // Extension login on desktop mirrors Kotlin: validate extension/password/domain locally, save session,
    // then resolve company/contact context using api/extensions?extension={extension}.
    public async Task<SipSession> ExtensionLoginAsync(string extension, string password, string domain, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(extension) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(domain))
            throw new InvalidOperationException("Extension, password, and domain are required.");

        var session = new SipSession { Extension = extension.Trim(), Password = password, Domain = domain.Trim(), Registered = true, Status = "Registered" };
        _state.SetSession(session);
        var extensions = await GetExtensionsAsync(session.Extension, ct);
        var mine = extensions.FirstOrDefault(x => x.Extension == session.Extension) ?? extensions.FirstOrDefault();
        if (mine is not null) _state.SetCompanyFromExtension(mine);
        await UpdatePresenceAsync(new PresenceRequest { Extension = session.Extension }, ct);
        return _state.Session;
    }

    public Task RegisterFirebaseTokenAsync(FirebaseTokenRequest request, CancellationToken ct = default) => PostAsync("api/firebase/register-token", request, ct);
    public Task<List<ExtensionDto>> GetExtensionsAsync(string extension, CancellationToken ct = default) => GetAsync<List<ExtensionDto>>($"api/extensions?extension={E(extension)}", ct);
    public Task UpdatePresenceAsync(PresenceRequest request, CancellationToken ct = default) => PostAsync("api/extensions/presence", request, ct);
    public Task<ChangePasswordResponse> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default) => PostAsync<ChangePasswordResponse>("api/extensions/change-password", request, ct);


    public Task SaveChatMessageAsync(SaveChatMessageRequest request, CancellationToken ct = default) => PostAsync("api/chat/save", request, ct);
    public Task<List<RemoteChatMessage>> GetConversationAsync(string userA, string userB, CancellationToken ct = default) => GetAsync<List<RemoteChatMessage>>($"api/chat/conversation?userA={E(userA)}&userB={E(userB)}", ct);
    public Task DeleteMessageAsync(MessageActionRequest request, CancellationToken ct = default) => PostAsync("api/chat/delete", request, ct);
    public Task ReactToMessageAsync(ReactionRequest request, CancellationToken ct = default) => PostAsync("api/chat/reaction", request, ct);
    public Task MarkMessageReadAsync(MessageStatusActionRequest request, CancellationToken ct = default) => PostAsync("api/chat/read", request, ct);
    public Task MarkMessageDeliveredAsync(MessageStatusActionRequest request, CancellationToken ct = default) => PostAsync("api/chat/delivered", request, ct);


    public Task<WorkDeskDashboardDto> GetWorkDeskDashboardAsync(int companyId, string extension, CancellationToken ct = default) => GetAsync<WorkDeskDashboardDto>($"api/companies/{companyId}/worktasks/dashboard/{E(extension)}", ct);
    public Task<List<WorkTaskDto>> GetMyWorkTasksAsync(int companyId, string extension, CancellationToken ct = default) => GetAsync<List<WorkTaskDto>>($"api/companies/{companyId}/worktasks/my-tasks/{E(extension)}", ct);
    public Task<WorkTaskDetailResponse> GetWorkTaskAsync(
        int companyId,
        string taskId,
        string extension,
        CancellationToken ct = default) =>
        GetAsync<WorkTaskDetailResponse>(
            $"api/companies/{companyId}/worktasks/{E(taskId)}?extension={E(extension)}",
            ct);
    public Task AddWorkTaskCommentAsync(int companyId, string taskId, AddWorkTaskCommentRequest request, CancellationToken ct = default) => PostAsync($"api/companies/{companyId}/worktasks/{E(taskId)}/comment", request, ct);
    public Task UpdateWorkTaskStatusAsync(int companyId, string taskId, UpdateWorkTaskStatusRequest request, CancellationToken ct = default) => PostAsync($"api/companies/{companyId}/worktasks/{E(taskId)}/status", request, ct);
    public Task ApproveWorkTaskAsync(int companyId, string taskId, ApproveTaskRequest request, CancellationToken ct = default) => PostAsync($"api/companies/{companyId}/worktasks/{E(taskId)}/approval", request, ct);
    public Task<WorkTaskDto> CreateWorkTaskAsync(int companyId, CreateWorkTaskRequest request, CancellationToken ct = default) => PostAsync<WorkTaskDto>($"api/companies/{companyId}/worktasks/create", request, ct);
    public Task CompleteChecklistItemAsync(int companyId, string taskId, string checklistItemId, CompleteChecklistItemRequest request, CancellationToken ct = default) => PostAsync($"api/companies/{companyId}/worktasks/{E(taskId)}/checklist/{E(checklistItemId)}/complete", request, ct);
    public Task<List<WorkTaskTemplateDto>> GetWorkTaskTemplatesAsync(int companyId, CancellationToken ct = default) => GetAsync<List<WorkTaskTemplateDto>>($"api/companies/{companyId}/worktasks/templates", ct);
    public Task<List<WorkTaskCreatorDto>> GetWorkTaskCreatorsAsync(int companyId, CancellationToken ct = default) => GetAsync<List<WorkTaskCreatorDto>>($"api/companies/{companyId}/worktasks/creators", ct);
    public Task<WorkTaskDto> UpdateWorkTaskAsync(int companyId, string taskId, UpdateWorkTaskRequest request, CancellationToken ct = default) => PostAsync<WorkTaskDto>($"api/companies/{companyId}/worktasks/{E(taskId)}/update", request, ct);
    public Task<byte[]> DownloadSingleTaskReportPdfAsync(int companyId, string taskId, string extension, CancellationToken ct = default) => _http.GetByteArrayAsync($"api/companies/{companyId}/worktasks/{E(taskId)}/reports/ai-summary/pdf?extension={E(extension)}", ct);

    public async Task<WorkTaskAttachmentUploadResponse> UploadWorkTaskAttachmentAsync(
        int companyId,
        string taskId,
        string uploadedByExtension,
        IBrowserFile file,
        long maxAllowedSize = 50 * 1024 * 1024,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(file);

        if (string.IsNullOrWhiteSpace(taskId))
            throw new InvalidOperationException("Task ID is required.");

        if (string.IsNullOrWhiteSpace(uploadedByExtension))
            throw new InvalidOperationException("Uploader extension is required.");

        using var form = new MultipartFormDataContent();

        await using var stream =
            file.OpenReadStream(
                maxAllowedSize,
                ct);

        using var fileContent =
            new StreamContent(stream);

        fileContent.Headers.ContentType =
            new MediaTypeHeaderValue(
                string.IsNullOrWhiteSpace(file.ContentType)
                    ? "application/octet-stream"
                    : file.ContentType);

        form.Add(
            fileContent,
            "file",
            file.Name);

        form.Add(
            new StringContent(
                uploadedByExtension.Trim()),
            "uploadedByExtension");

        using var response =
            await _http.PostAsync(
                $"api/companies/{companyId}/worktasks/{E(taskId)}/upload",
                form,
                ct);

        await EnsureSuccess(response);

        return await response.Content
                   .ReadFromJsonAsync<WorkTaskAttachmentUploadResponse>(
                       JsonOptions,
                       ct)
               ?? new WorkTaskAttachmentUploadResponse();
    }

    public Task<List<MailAccountDto>> GetMailAccountsAsync(int companyId, string extension, CancellationToken ct = default) => GetAsync<List<MailAccountDto>>($"api/v1/email/accounts?companyId={companyId}&extension={E(extension)}", ct);
    public Task<List<MailFolderDto>> GetMailFoldersAsync(long accountId, string extension, CancellationToken ct = default) => GetAsync<List<MailFolderDto>>($"api/v1/email/accounts/{accountId}/folders?extension={E(extension)}", ct);
    public Task<MailMessagePageDto> GetMailMessagesAsync(long accountId, string extension, long? folderId = null, string? search = null, int page = 1, int pageSize = 30, CancellationToken ct = default)
    {
        var url = $"api/v1/email/accounts/{accountId}/messages?extension={E(extension)}&page={page}&pageSize={pageSize}";
        if (folderId.HasValue) url += $"&folderId={folderId}";
        if (!string.IsNullOrWhiteSpace(search)) url += $"&search={E(search)}";
        return GetAsync<MailMessagePageDto>(url, ct);
    }
    public Task<MailMessageDetailDto> GetMailMessageAsync(long messageId, string extension, CancellationToken ct = default) => GetAsync<MailMessageDetailDto>($"api/v1/email/messages/{messageId}?extension={E(extension)}", ct);
    public Task<MailOAuthStartResponse> StartMailOAuthAsync(MailOAuthStartRequest request, CancellationToken ct = default) => PostAsync<MailOAuthStartResponse>("api/v1/email/oauth/start", request, ct);
    public Task<MailAccountDto> CompleteMailOAuthAsync(MailOAuthCallbackRequest request, CancellationToken ct = default) => PostAsync<MailAccountDto>("api/v1/email/oauth/callback", request, ct);
    public Task<MailAccountDto> ConnectMailAccountAsync(ConnectMailAccountRequest request, CancellationToken ct = default) => PostAsync<MailAccountDto>("api/v1/email/connect/imap-smtp", request, ct);
    public Task<ApiSuccessResponse> SendMailAsync(SendMailRequest request, CancellationToken ct = default) => PostAsync<ApiSuccessResponse>("api/v1/email/send", request, ct);
    public Task<ApiSuccessResponse> SyncMailAccountAsync(long accountId, string extension, CancellationToken ct = default) => PostAsync<ApiSuccessResponse>($"api/v1/email/accounts/{accountId}/sync?extension={E(extension)}", new { }, ct);
    public Task<ApiSuccessResponse> MarkMailReadAsync(long messageId, string extension, bool isRead = true, CancellationToken ct = default) => PostAsync<ApiSuccessResponse>($"api/v1/email/messages/{messageId}/read?extension={E(extension)}&isRead={isRead.ToString().ToLowerInvariant()}", new { }, ct);
    public Task<ApiSuccessResponse> StarMailAsync(long messageId, string extension, bool isStarred = true, CancellationToken ct = default) => PostAsync<ApiSuccessResponse>($"api/v1/email/messages/{messageId}/star?extension={E(extension)}&isStarred={isStarred.ToString().ToLowerInvariant()}", new { }, ct);
    public Task<WorkTaskDto> ConvertMailToTaskAsync(ConvertMailToTaskRequest request, CancellationToken ct = default) => PostAsync<WorkTaskDto>("api/v1/email/create-task", request, ct);
    public Task<List<MailMessageDetailDto>> GetMailThreadAsync(string threadId, string extension, CancellationToken ct = default) => GetAsync<List<MailMessageDetailDto>>($"api/v1/email/threads/{E(threadId)}?extension={E(extension)}", ct);
    public Task<ApiSuccessResponse> ReplyMailAsync(ReplyMailRequest request, CancellationToken ct = default) => PostAsync<ApiSuccessResponse>("api/v1/email/reply", request, ct);
    public Task<ApiSuccessResponse> ReplyAllMailAsync(ReplyMailRequest request, CancellationToken ct = default) => PostAsync<ApiSuccessResponse>("api/v1/email/replyall", request, ct);
    public Task<ApiSuccessResponse> ForwardMailAsync(ForwardMailRequest request, CancellationToken ct = default) => PostAsync<ApiSuccessResponse>("api/v1/email/forward", request, ct);
    public Task<MailMessageDetailDto> SaveMailDraftAsync(SaveDraftRequest request, CancellationToken ct = default) => PostAsync<MailMessageDetailDto>("api/v1/email/draft", request, ct);
    public async Task<ApiSuccessResponse> DeleteMailAsync(long messageId, string extension, CancellationToken ct = default) { using var res = await _http.DeleteAsync($"api/v1/email/messages/{messageId}?extension={E(extension)}", ct); await EnsureSuccess(res); return await res.Content.ReadFromJsonAsync<ApiSuccessResponse>(JsonOptions, ct) ?? new(); }
    public Task<ApiSuccessResponse> MoveMailAsync(long messageId, MoveMailRequest request, CancellationToken ct = default) => PostAsync<ApiSuccessResponse>($"api/v1/email/messages/{messageId}/move", request, ct);
    public Task<ApiSuccessResponse> CopyMailAsync(long messageId, MoveMailRequest request, CancellationToken ct = default) => PostAsync<ApiSuccessResponse>($"api/v1/email/messages/{messageId}/copy", request, ct);
    public Task<byte[]> DownloadMailAttachmentAsync(long attachmentId, string extension, CancellationToken ct = default) => _http.GetByteArrayAsync($"api/v1/email/attachments/{attachmentId}?extension={E(extension)}", ct);
    public Task<EmailAiAnalyzeResponse> AnalyzeEmailThreadAsync(EmailAiAnalyzeRequest request, CancellationToken ct = default) => PostAsync<EmailAiAnalyzeResponse>("api/v1/email/ai/analyze-thread", request, ct);

    public Task<CreateMeetingResponse> CreateMeetingAsync(int companyId, CreateMeetingRequest request, CancellationToken ct = default) => PostAsync<CreateMeetingResponse>($"api/companies/{companyId}/meetings/create", request, ct);
    public Task<MeetingListResponse> GetMeetingsAsync(int companyId, string extension, CancellationToken ct = default) => GetAsync<MeetingListResponse>($"api/companies/{companyId}/meetings?extension={E(extension)}", ct);
    public Task<MeetingSingleResponse> GetMeetingAsync(int companyId, string meetingId, string extension, CancellationToken ct = default) => GetAsync<MeetingSingleResponse>($"api/companies/{companyId}/meetings/{E(meetingId)}?extension={E(extension)}", ct);
    public Task<MeetingControlResponse> StartMeetingAsync(int companyId, string meetingId, MeetingActionRequest request, CancellationToken ct = default) => PostAsync<MeetingControlResponse>($"api/companies/{companyId}/meetings/{E(meetingId)}/start", request, ct);
    public Task<MeetingControlResponse> EndMeetingAsync(int companyId, string meetingId, MeetingActionRequest request, CancellationToken ct = default) => PostAsync<MeetingControlResponse>($"api/companies/{companyId}/meetings/{E(meetingId)}/end", request, ct);
    public Task<MeetingControlResponse> LockMeetingAsync(int companyId, string meetingId, MeetingActionRequest request, CancellationToken ct = default) => PostAsync<MeetingControlResponse>($"api/companies/{companyId}/meetings/{E(meetingId)}/lock", request, ct);
    public Task<MeetingControlResponse> UnlockMeetingAsync(int companyId, string meetingId, MeetingActionRequest request, CancellationToken ct = default) => PostAsync<MeetingControlResponse>($"api/companies/{companyId}/meetings/{E(meetingId)}/unlock", request, ct);
    public Task<MeetingLiveResponse> GetLiveMeetingMembersAsync(int companyId, string meetingId, string extension, CancellationToken ct = default) => GetAsync<MeetingLiveResponse>($"api/companies/{companyId}/meetings/{E(meetingId)}/live?extension={E(extension)}", ct);
    public Task<SimpleSuccessResponse> MuteMeetingMemberAsync(int companyId, string meetingId, MeetingMemberActionRequest request, CancellationToken ct = default) => PostAsync<SimpleSuccessResponse>($"api/companies/{companyId}/meetings/{E(meetingId)}/mute", request, ct);
    public Task<SimpleSuccessResponse> UnmuteMeetingMemberAsync(int companyId, string meetingId, MeetingMemberActionRequest request, CancellationToken ct = default) => PostAsync<SimpleSuccessResponse>($"api/companies/{companyId}/meetings/{E(meetingId)}/unmute", request, ct);
    public Task<SimpleSuccessResponse> KickMeetingMemberAsync(int companyId, string meetingId, MeetingMemberActionRequest request, CancellationToken ct = default) => PostAsync<SimpleSuccessResponse>($"api/companies/{companyId}/meetings/{E(meetingId)}/kick", request, ct);


    public async Task<MediaUploadResult> UploadVoiceAsync(
        IBrowserFile file,
        CancellationToken cancellationToken = default)
    {
        return await UploadMediaAsync(
            "api/media/upload-voice",
            file,
            25 * 1024 * 1024,
            cancellationToken);
    }

    public async Task<MediaUploadResult> UploadAttachmentAsync(
        IBrowserFile file,
        CancellationToken cancellationToken = default)
    {
        return await UploadMediaAsync(
            "api/media/upload-attachment",
            file,
            50 * 1024 * 1024,
            cancellationToken);
    }

    public async Task<MediaUploadResult> UploadVoiceBytesAsync(
        byte[] bytes,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        using var content = new MultipartFormDataContent();

        using var fileContent =
            new ByteArrayContent(bytes);

        fileContent.Headers.ContentType =
            new MediaTypeHeaderValue(
                string.IsNullOrWhiteSpace(contentType)
                    ? "audio/webm"
                    : contentType);

        content.Add(
            fileContent,
            "file",
            string.IsNullOrWhiteSpace(fileName)
                ? $"voice-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}.webm"
                : fileName);

        using var response = await _http.PostAsync(
            "api/media/upload-voice",
            content,
            cancellationToken);

        return await ReadMediaUploadResponseAsync(
            response,
            cancellationToken);
    }

    private async Task<MediaUploadResult> UploadMediaAsync(
        string endpoint,
        IBrowserFile file,
        long maximumSize,
        CancellationToken cancellationToken)
    {
        if (file is null)
        {
            throw new ArgumentNullException(nameof(file));
        }

        using var content = new MultipartFormDataContent();

        await using var stream =
            file.OpenReadStream(
                maximumSize,
                cancellationToken);

        using var fileContent =
            new StreamContent(stream);

        fileContent.Headers.ContentType =
            new MediaTypeHeaderValue(
                string.IsNullOrWhiteSpace(file.ContentType)
                    ? "application/octet-stream"
                    : file.ContentType);

        content.Add(
            fileContent,
            "file",
            file.Name);

        using var response = await _http.PostAsync(
            endpoint,
            content,
            cancellationToken);

        return await ReadMediaUploadResponseAsync(
            response,
            cancellationToken);
    }

    private static async Task<MediaUploadResult>
        ReadMediaUploadResponseAsync(
            HttpResponseMessage response,
            CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            var error =
                await response.Content.ReadAsStringAsync(
                    cancellationToken);

            throw new HttpRequestException(
                string.IsNullOrWhiteSpace(error)
                    ? $"Media upload failed with status " +
                      $"{(int)response.StatusCode}."
                    : error);
        }

        return await response.Content.ReadFromJsonAsync<
                   MediaUploadResult>(
                   cancellationToken:
                       cancellationToken)
               ?? throw new InvalidOperationException(
                   "The media server returned an empty response.");
    }

}
