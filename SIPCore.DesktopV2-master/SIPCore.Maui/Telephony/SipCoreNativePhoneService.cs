using SIPCore.App.Shared.Services;
using SIPCore.App.Shared.Telephony;
using System.Text.Json;

namespace SIPCore.Maui.Telephony;

public sealed class SipCoreNativePhoneService :
    ISipPhoneService,
    IAsyncDisposable
{
    private static readonly JsonSerializerOptions StateJsonOptions =
        new()
        {
            PropertyNameCaseInsensitive = true
        };

    private readonly ISoundService _soundService;

    private readonly CancellationTokenSource _stop =
        new();

    private SipCoreNativeBridge? _bridge;
    private Task? _pollTask;

    private SipCallState _lastCallState =
        SipCallState.Idle;

    private string? _lastCallId;
    private bool _lastCallWasIncoming;
    private DateTimeOffset? _connectedAt;
    private bool _disposed;

    public SipCoreNativePhoneService(
        ISoundService soundService)
    {
        _soundService =
            soundService;
    }

    public SipRegistrationState RegistrationState
    {
        get;
        private set;
    } = SipRegistrationState.Offline;

    public SipCallSnapshot? ActiveCall
    {
        get;
        private set;
    }

    public bool IsSimulation =>
        ReadMode().Equals(
            "stub",
            StringComparison.OrdinalIgnoreCase);

    public string EngineName =>
        IsSimulation
            ? "SIPCore.Native stub"
            : "SIPCore.Native PJSUA2";

    public event EventHandler? StateChanged;

    public async Task RegisterAsync(
        SipRegistrationOptions options,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        ArgumentNullException.ThrowIfNull(
            options);

        await EnsureInitializedAsync(
            cancellationToken);

        var port =
            options.Port > 0
                ? options.Port
                : options.Transport.Equals(
                    "TLS",
                    StringComparison.OrdinalIgnoreCase)
                    ? 5061
                    : 5060;

        Check(
            _bridge!.Register(
                options.Extension,
                options.Password,
                options.Domain,
                options.Transport,
                port,
                options.OutboundProxy ?? string.Empty,
                string.IsNullOrWhiteSpace(
                    options.DisplayName)
                    ? options.Extension
                    : options.DisplayName));
    }

    public async Task UnregisterAsync(
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        await StopCallSoundsSafelyAsync();

        if (_bridge is not null)
        {
            Check(
                _bridge.Unregister());
        }

        ActiveCall =
            null;

        RegistrationState =
            SipRegistrationState.Offline;

        ResetCallTracking();

        RaiseStateChanged();
    }

    public async Task CallAsync(
        string destination,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        if (string.IsNullOrWhiteSpace(
            destination))
        {
            throw new ArgumentException(
                "A destination is required.",
                nameof(destination));
        }

        await EnsureInitializedAsync(
            cancellationToken);

        /*
         * Stop any old ringtone or ringback before beginning
         * another call.
         */
        await StopCallSoundsSafelyAsync();

        Check(
            _bridge!.MakeCall(
                destination.Trim()));
    }

    public async Task AnswerAsync(
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        var call =
            RequireActiveCall();

        /*
         * Stop the incoming ringtone immediately when the
         * user answers, without waiting for the next poll.
         */
        await StopCallSoundsSafelyAsync();

        Check(
            _bridge!.Answer(
                call.CallId));
    }

    public async Task HangupAsync(
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        var call =
            RequireActiveCall();

        /*
         * Stop ringtone/ringback immediately when the user
         * rejects or ends the call.
         */
        await StopCallSoundsSafelyAsync();

        Check(
            _bridge!.Hangup(
                call.CallId,
                0));
    }

    public Task SetMuteAsync(
        bool isMuted,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        var call =
            RequireActiveCall();

        Check(
            _bridge!.Mute(
                call.CallId,
                isMuted));

        return Task.CompletedTask;
    }

    public Task SetHoldAsync(
        bool isOnHold,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        var call =
            RequireActiveCall();

        Check(
            _bridge!.Hold(
                call.CallId,
                isOnHold));

        return Task.CompletedTask;
    }

    public Task SendDtmfAsync(
        string digits,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        if (string.IsNullOrWhiteSpace(
            digits))
        {
            return Task.CompletedTask;
        }

        var call =
            RequireActiveCall();

        Check(
            _bridge!.Dtmf(
                call.CallId,
                digits.Trim()));

        return Task.CompletedTask;
    }

    private async Task EnsureInitializedAsync(
        CancellationToken cancellationToken)
    {
        ThrowIfDisposed();

        if (_bridge is not null)
        {
            return;
        }

        var nativePath =
            ResolveNativeLibraryPath()
            ?? throw new FileNotFoundException(
                "SIPCore.Native was not found. Build or copy " +
                "native/windows/x64/sipcore_native.dll or the " +
                "Mac Catalyst native library.");

        _bridge =
            new SipCoreNativeBridge(
                nativePath);

        Check(
            _bridge.Initialize(
                "SIPCore Desktop/1.0.0",
                4));

        _pollTask =
            Task.Run(
                () => PollAsync(
                    _stop.Token),
                CancellationToken.None);

        await Task.CompletedTask;
    }

    private async Task PollAsync(
        CancellationToken cancellationToken)
    {
        using var timer =
            new PeriodicTimer(
                TimeSpan.FromMilliseconds(250));

        try
        {
            while (await timer.WaitForNextTickAsync(
                       cancellationToken))
            {
                NativeState? nativeState;

                try
                {
                    var json =
                        _bridge?.GetState();

                    if (string.IsNullOrWhiteSpace(
                        json))
                    {
                        continue;
                    }

                    nativeState =
                        JsonSerializer.Deserialize<NativeState>(
                            json,
                            StateJsonOptions);
                }
                catch (JsonException)
                {
                    /*
                     * Ignore a malformed state snapshot and
                     * continue polling the native engine.
                     */
                    continue;
                }
                catch (ObjectDisposedException)
                {
                    return;
                }

                if (nativeState is null)
                {
                    continue;
                }

                RegistrationState =
                    ParseRegistrationState(
                        nativeState.RegistrationState);

                System.Diagnostics.Debug.WriteLine(
                    $"SIPCore.Native state: registration={nativeState.RegistrationState}, " +
                    $"callId={nativeState.Call?.CallId}, " +
                    $"state={nativeState.Call?.State}, " +
                    $"incoming={nativeState.Call?.IsIncoming}");

                var previousCall =
                    ActiveCall;

                ActiveCall =
                    CreateCallSnapshot(
                        nativeState.Call);

                await ProcessCallSoundTransitionAsync(
                    previousCall,
                    ActiveCall);

                RaiseStateChanged();
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when the application shuts down.
        }
        catch (ObjectDisposedException)
        {
            // Expected if the native bridge closes during exit.
        }
        catch
        {
            /*
             * A polling failure should not crash the MAUI app.
             * Mark registration offline and stop local sounds.
             */
            RegistrationState =
                SipRegistrationState.Offline;

            ActiveCall =
                null;

            await StopCallSoundsSafelyAsync();

            ResetCallTracking();

            RaiseStateChanged();
        }
    }

    private async Task ProcessCallSoundTransitionAsync(
        SipCallSnapshot? previousCall,
        SipCallSnapshot? currentCall)
    {
        /*
         * A call disappeared from native state. This means it
         * ended, failed, was rejected or was cancelled.
         */
        if (currentCall is null)
        {
            if (previousCall is not null ||
                !string.IsNullOrWhiteSpace(
                    _lastCallId))
            {
                await StopCallSoundsSafelyAsync();
            }

            ResetCallTracking();

            return;
        }

        var isNewCall =
            !string.Equals(
                _lastCallId,
                currentCall.CallId,
                StringComparison.Ordinal);

        var stateChanged =
            currentCall.State !=
            _lastCallState;

        var directionChanged =
            currentCall.IsIncoming !=
            _lastCallWasIncoming;

        /*
         * Only change audio when the call ID, direction or call
         * state changes. This prevents a looping sound from being
         * restarted every 250 milliseconds.
         */
        if (isNewCall ||
            stateChanged ||
            directionChanged)
        {
            await HandleCallStateAsync(
                currentCall.State,
                currentCall.IsIncoming);
        }

        _lastCallId =
            currentCall.CallId;

        _lastCallState =
            currentCall.State;

        _lastCallWasIncoming =
            currentCall.IsIncoming;
    }

    private async Task HandleCallStateAsync(
     SipCallState state,
     bool isIncoming)
    {
        try
        {
            switch (state)
            {
                case SipCallState.Calling:
                    await _soundService
                        .PlayOutgoingRingbackAsync(
                            _stop.Token);
                    break;

                case SipCallState.Ringing:
                    if (isIncoming)
                    {
                        await _soundService
                            .PlayIncomingRingtoneAsync(
                                _stop.Token);
                    }
                    else
                    {
                        await _soundService
                            .PlayOutgoingRingbackAsync(
                                _stop.Token);
                    }

                    break;

                case SipCallState.Connected:
                case SipCallState.Held:
                case SipCallState.Ended:
                case SipCallState.Failed:
                case SipCallState.Idle:
                    await _soundService
                        .StopCallSoundsAsync();
                    break;

                default:
                    await _soundService
                        .StopCallSoundsAsync();
                    break;
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when ending a call or closing the app.
        }
        catch (Exception exception)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Call sound failed: {exception}");
        }
    }

    private static SipRegistrationState ParseRegistrationState(
        string? value)
    {
        return Enum.TryParse<SipRegistrationState>(
            value,
            true,
            out var parsed)
            ? parsed
            : SipRegistrationState.Offline;
    }

    private SipCallSnapshot? CreateCallSnapshot(
        NativeCall? call)
    {
        if (call is null ||
            string.IsNullOrWhiteSpace(
                call.CallId))
        {
            _connectedAt =
                null;

            return null;
        }

        var callState =
            ParseCallState(
                call.State,
                call.IsIncoming);

        /*
         * The native StartedAt value represents call creation,
         * not necessarily answer time. Start the visible duration
         * only when the call first reaches Connected.
         */
        if (callState == SipCallState.Connected)
        {
            _connectedAt ??=
                DateTimeOffset.UtcNow;
        }
        else if (callState is SipCallState.Ended or
                 SipCallState.Failed or
                 SipCallState.Idle)
        {
            _connectedAt =
                null;
        }

        var remoteExtension =
            call.RemoteExtension
            ?? string.Empty;

        var displayName =
            !string.IsNullOrWhiteSpace(
                call.DisplayName)
                ? call.DisplayName
                : !string.IsNullOrWhiteSpace(
                    remoteExtension)
                    ? remoteExtension
                    : "Unknown caller";

        return new SipCallSnapshot(
            call.CallId,
            remoteExtension,
            displayName,
            callState,
            call.IsIncoming,
            _connectedAt
            ?? DateTimeOffset.UtcNow);
    }

    private static SipCallState ParseCallState(
        string? nativeState,
        bool isIncoming)
    {
        var value =
            nativeState?
                .Trim()
                .Replace("_", string.Empty)
                .Replace("-", string.Empty)
                .Replace(" ", string.Empty)
                .ToUpperInvariant()
            ?? string.Empty;

        return value switch
        {
            "INCOMING" or
            "INCOMINGCALL" or
            "EARLY" or
            "RINGING" =>
                SipCallState.Ringing,

            "CALLING" or
            "DIALING" or
            "DIALLING" =>
                SipCallState.Calling,

            "CONNECTING" =>
                isIncoming
                    ? SipCallState.Ringing
                    : SipCallState.Calling,

            "CONFIRMED" or
            "CONNECTED" or
            "ACTIVE" =>
                SipCallState.Connected,

            "HELD" or
            "HOLD" =>
                SipCallState.Held,

            "DISCONNECTED" or
            "ENDED" or
            "TERMINATED" or
            "CLOSED" =>
                SipCallState.Ended,

            "FAILED" or
            "ERROR" =>
                SipCallState.Failed,

            "IDLE" or
            "" =>
                SipCallState.Idle,

            _ when Enum.TryParse<SipCallState>(
                nativeState,
                true,
                out var parsed) =>
                parsed,

            _ =>
                SipCallState.Idle
        };
    }

    private void RaiseStateChanged()
    {
        MainThread.BeginInvokeOnMainThread(
            () =>
            {
                if (!_disposed)
                {
                    StateChanged?.Invoke(
                        this,
                        EventArgs.Empty);
                }
            });
    }

    private async Task StopCallSoundsSafelyAsync()
    {
        try
        {
            await _soundService
                .StopCallSoundsAsync();
        }
        catch
        {
            // Sound failures must not break call controls.
        }
    }

    private SipCallSnapshot RequireActiveCall()
    {
        return ActiveCall
               ?? throw new InvalidOperationException(
                   "There is no active call.");
    }

    private void Check(
        int result)
    {
        if (result == 0)
        {
            return;
        }

        throw new InvalidOperationException(
            $"SIPCore.Native error {result}: " +
            $"{_bridge?.GetLastError()}");
    }

    private void ResetCallTracking()
    {
        _lastCallId =
            null;

        _lastCallState =
            SipCallState.Idle;

        _lastCallWasIncoming =
            false;

        _connectedAt =
            null;
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(
            _disposed,
            this);
    }

    private static string ReadMode()
    {
        try
        {
            var path =
                Path.Combine(
                    AppContext.BaseDirectory,
                    "sipcore_native.mode");

            return File.Exists(path)
                ? File.ReadAllText(path).Trim()
                : "native";
        }
        catch
        {
            return "native";
        }
    }

    private static string? ResolveNativeLibraryPath()
    {
        var baseDirectory =
            AppContext.BaseDirectory;

        string[] candidates;

        if (OperatingSystem.IsWindows())
        {
            candidates =
            [
                Path.Combine(
                    baseDirectory,
                    "sipcore_native.dll"),

                Path.Combine(
                    baseDirectory,
                    "runtimes",
                    "win-x64",
                    "native",
                    "sipcore_native.dll")
            ];
        }
        else
        {
            candidates =
            [
                Path.Combine(
                    baseDirectory,
                    "libsipcore_native.dylib"),

                Path.Combine(
                    baseDirectory,
                    "runtimes",
                    "maccatalyst",
                    "native",
                    "libsipcore_native.dylib")
            ];
        }

        return candidates.FirstOrDefault(
            File.Exists);
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed =
            true;

        await StopCallSoundsSafelyAsync();

        _stop.Cancel();

        if (_pollTask is not null)
        {
            try
            {
                await _pollTask;
            }
            catch (OperationCanceledException)
            {
            }
            catch
            {
            }
        }

        try
        {
            if (_bridge is not null)
            {
                _bridge.Unregister();
            }
        }
        catch
        {
        }

        _bridge?.Dispose();
        _stop.Dispose();

        ActiveCall =
            null;

        RegistrationState =
            SipRegistrationState.Offline;

        ResetCallTracking();
    }

    private sealed class NativeState
    {
        public string? RegistrationState
        {
            get;
            set;
        }

        public NativeCall? Call
        {
            get;
            set;
        }
    }

    private sealed class NativeCall
    {
        public string CallId
        {
            get;
            set;
        } = string.Empty;

        public string? RemoteExtension
        {
            get;
            set;
        }

        public string? DisplayName
        {
            get;
            set;
        }

        public string? State
        {
            get;
            set;
        }

        public bool IsIncoming
        {
            get;
            set;
        }

        public DateTimeOffset? StartedAt
        {
            get;
            set;
        }
    }
}