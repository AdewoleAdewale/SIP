namespace SIPCore.App.Shared.Telephony;

// Keeps the shared UI executable before the native PJSIP library is linked.
// Replace this registration in each platform host with Windows/Apple implementations.
public sealed class DevelopmentSipPhoneService : ISipPhoneService
{
    public SipRegistrationState RegistrationState { get; private set; } = SipRegistrationState.Offline;
    public SipCallSnapshot? ActiveCall { get; private set; }
    public bool IsSimulation => true;
    public string EngineName => "Browser simulation";
    public event EventHandler? StateChanged;

    public async Task RegisterAsync(SipRegistrationOptions options, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(options.Extension) || string.IsNullOrWhiteSpace(options.Password) || string.IsNullOrWhiteSpace(options.Domain))
            throw new InvalidOperationException("Extension, password and domain are required.");
        RegistrationState = SipRegistrationState.Registering; Raise();
        await Task.Delay(150, cancellationToken);
        RegistrationState = SipRegistrationState.Registered; Raise();
    }
    public Task UnregisterAsync(CancellationToken cancellationToken = default) { RegistrationState = SipRegistrationState.Offline; ActiveCall = null; Raise(); return Task.CompletedTask; }
    public Task CallAsync(string destination, CancellationToken cancellationToken = default) { ActiveCall = new(Guid.NewGuid().ToString("N"), destination, destination, SipCallState.Calling, false, DateTimeOffset.UtcNow); Raise(); return Task.CompletedTask; }
    public Task AnswerAsync(CancellationToken cancellationToken = default) { if (ActiveCall is not null) ActiveCall = ActiveCall with { State = SipCallState.Connected }; Raise(); return Task.CompletedTask; }
    public Task HangupAsync(CancellationToken cancellationToken = default) { ActiveCall = null; Raise(); return Task.CompletedTask; }
    public Task SetMuteAsync(bool muted, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task SetHoldAsync(bool held, CancellationToken cancellationToken = default) { if (ActiveCall is not null) ActiveCall = ActiveCall with { State = held ? SipCallState.Held : SipCallState.Connected }; Raise(); return Task.CompletedTask; }
    public Task SendDtmfAsync(string digits, CancellationToken cancellationToken = default) => Task.CompletedTask;
    private void Raise() => StateChanged?.Invoke(this, EventArgs.Empty);
}
