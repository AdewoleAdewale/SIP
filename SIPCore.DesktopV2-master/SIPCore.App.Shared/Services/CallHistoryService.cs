using System.Text.Json;
using SIPCore.App.Shared.Models;
using SIPCore.App.Shared.Telephony;

namespace SIPCore.App.Shared.Services;

public sealed class CallHistoryService : IAsyncDisposable
{
    private const int MaximumHistoryItems = 500;

    private readonly ISipPhoneService _sipPhone;
    private readonly SemaphoreSlim _fileLock = new(1, 1);

    private readonly string _historyFilePath;

    private List<CallHistoryItem> _items = [];

    private SipCallSnapshot? _trackedCall;
    private bool _trackedCallConnected;
    private bool _initialized;
    private bool _disposed;

    public CallHistoryService(ISipPhoneService sipPhone)
    {
        _sipPhone = sipPhone;

        var dataDirectory = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "SIPCore");

        Directory.CreateDirectory(dataDirectory);

        _historyFilePath = Path.Combine(
            dataDirectory,
            "call-history.json");
    }

    public event EventHandler? HistoryChanged;

    public IReadOnlyList<CallHistoryItem> Items =>
        _items
            .OrderByDescending(item => item.StartedAt)
            .ToList();

    public async Task InitializeAsync(
        CancellationToken cancellationToken = default)
    {
        if (_initialized)
        {
            return;
        }

        await _fileLock.WaitAsync(cancellationToken);

        try
        {
            if (_initialized)
            {
                return;
            }

            _items = await LoadFromDiskAsync(
                cancellationToken);

            _sipPhone.StateChanged += OnPhoneStateChanged;

            if (_sipPhone.ActiveCall is not null)
            {
                TrackActiveCall(_sipPhone.ActiveCall);
            }

            _initialized = true;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task ClearAsync(
        CancellationToken cancellationToken = default)
    {
        await InitializeAsync(cancellationToken);

        await _fileLock.WaitAsync(cancellationToken);

        try
        {
            _items.Clear();

            await SaveToDiskAsync(cancellationToken);
        }
        finally
        {
            _fileLock.Release();
        }

        RaiseHistoryChanged();
    }

    public async Task DeleteAsync(
        string historyId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(historyId))
        {
            return;
        }

        await InitializeAsync(cancellationToken);

        await _fileLock.WaitAsync(cancellationToken);

        try
        {
            _items.RemoveAll(item =>
                string.Equals(
                    item.Id,
                    historyId,
                    StringComparison.OrdinalIgnoreCase));

            await SaveToDiskAsync(cancellationToken);
        }
        finally
        {
            _fileLock.Release();
        }

        RaiseHistoryChanged();
    }

    private void OnPhoneStateChanged(
        object? sender,
        EventArgs eventArgs)
    {
        _ = HandlePhoneStateChangedAsync();
    }

    private async Task HandlePhoneStateChangedAsync()
    {
        if (_disposed)
        {
            return;
        }

        try
        {
            var activeCall = _sipPhone.ActiveCall;

            if (activeCall is not null)
            {
                if (_trackedCall is null ||
                    !string.Equals(
                        _trackedCall.CallId,
                        activeCall.CallId,
                        StringComparison.OrdinalIgnoreCase))
                {
                    TrackActiveCall(activeCall);
                }
                else
                {
                    _trackedCall = activeCall;
                }

                if (activeCall.State is
                    SipCallState.Connected or
                    SipCallState.Held)
                {
                    _trackedCallConnected = true;
                }

                return;
            }

            if (_trackedCall is not null)
            {
                await CompleteTrackedCallAsync();
            }
        }
        catch
        {
            // History logging must never interrupt calling.
        }
    }

    private void TrackActiveCall(
        SipCallSnapshot call)
    {
        _trackedCall = call;

        _trackedCallConnected =
            call.State is
                SipCallState.Connected or
                SipCallState.Held;
    }

    private async Task CompleteTrackedCallAsync()
    {
        var completedCall = _trackedCall;

        if (completedCall is null)
        {
            return;
        }

        _trackedCall = null;

        var connected = _trackedCallConnected;
        _trackedCallConnected = false;

        var endedAt = DateTimeOffset.UtcNow;

        var durationSeconds = connected
            ? Math.Max(
                0,
                (int)(endedAt - completedCall.StartedAt)
                    .TotalSeconds)
            : 0;

        var item = new CallHistoryItem
        {
            Id = Guid.NewGuid().ToString("N"),

            Number =
                string.IsNullOrWhiteSpace(
                    completedCall.RemoteExtension)
                    ? "Unknown"
                    : completedCall.RemoteExtension,

            DisplayName =
                string.IsNullOrWhiteSpace(
                    completedCall.DisplayName)
                    ? completedCall.RemoteExtension
                    : completedCall.DisplayName,

            StartedAt = completedCall.StartedAt,
            EndedAt = endedAt,

            IsIncoming = completedCall.IsIncoming,

            IsMissed =
                completedCall.IsIncoming &&
                !connected,

            DurationSeconds = durationSeconds,

            FinalState = completedCall.State.ToString()
        };

        await _fileLock.WaitAsync();

        try
        {
            _items.Insert(0, item);

            if (_items.Count > MaximumHistoryItems)
            {
                _items = _items
                    .OrderByDescending(x => x.StartedAt)
                    .Take(MaximumHistoryItems)
                    .ToList();
            }

            await SaveToDiskAsync(
                CancellationToken.None);
        }
        finally
        {
            _fileLock.Release();
        }

        RaiseHistoryChanged();
    }

    private async Task<List<CallHistoryItem>>
        LoadFromDiskAsync(
            CancellationToken cancellationToken)
    {
        if (!File.Exists(_historyFilePath))
        {
            return [];
        }

        try
        {
            await using var stream = File.OpenRead(
                _historyFilePath);

            return await JsonSerializer.DeserializeAsync<
                       List<CallHistoryItem>>(
                       stream,
                       cancellationToken:
                           cancellationToken)
                   ?? [];
        }
        catch
        {
            return [];
        }
    }

    private async Task SaveToDiskAsync(
        CancellationToken cancellationToken)
    {
        var temporaryPath =
            _historyFilePath + ".tmp";

        await using (var stream = File.Create(
                         temporaryPath))
        {
            await JsonSerializer.SerializeAsync(
                stream,
                _items,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                },
                cancellationToken);
        }

        File.Move(
            temporaryPath,
            _historyFilePath,
            true);
    }

    private void RaiseHistoryChanged()
    {
        HistoryChanged?.Invoke(
            this,
            EventArgs.Empty);
    }

    public ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return ValueTask.CompletedTask;
        }

        _sipPhone.StateChanged -= OnPhoneStateChanged;

        _fileLock.Dispose();

        _disposed = true;

        return ValueTask.CompletedTask;
    }
}