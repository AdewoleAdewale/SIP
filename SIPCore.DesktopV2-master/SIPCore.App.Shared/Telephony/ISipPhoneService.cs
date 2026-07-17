namespace SIPCore.App.Shared.Telephony;

public enum SipRegistrationState { Offline, Registering, Registered, Failed }
public enum SipCallState { Idle, Ringing, Calling, Connected, Held, Ended, Failed }

public sealed record SipRegistrationOptions(
    string Extension,
    string Password,
    string Domain,
    string Transport = "TLS",
    int Port = 0,
    string OutboundProxy = "",
    string DisplayName = "");

public sealed record SipCallSnapshot(
    string CallId,
    string RemoteExtension,
    string DisplayName,
    SipCallState State,
    bool IsIncoming,
    DateTimeOffset StartedAt);

public interface ISipPhoneService
{
    SipRegistrationState RegistrationState { get; }
    SipCallSnapshot? ActiveCall { get; }
    bool IsSimulation { get; }
    string EngineName { get; }
    event EventHandler? StateChanged;
    Task RegisterAsync(SipRegistrationOptions options, CancellationToken cancellationToken = default);
    Task UnregisterAsync(CancellationToken cancellationToken = default);
    Task CallAsync(string destination, CancellationToken cancellationToken = default);
    Task AnswerAsync(CancellationToken cancellationToken = default);
    Task HangupAsync(CancellationToken cancellationToken = default);
    Task SetMuteAsync(bool muted, CancellationToken cancellationToken = default);
    Task SetHoldAsync(bool held, CancellationToken cancellationToken = default);
    Task SendDtmfAsync(string digits, CancellationToken cancellationToken = default);
}
