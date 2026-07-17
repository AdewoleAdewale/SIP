#if IOS || MACCATALYST

using AVFoundation;
using Foundation;
using SIPCore.App.Shared.Services;

namespace SIPCore.Maui.Services;

public sealed class AppleSoundService :
    ISoundService,
    IDisposable
{
    private readonly SemaphoreSlim _initializationLock =
        new(1, 1);

    private AVAudioPlayer? _incomingPlayer;
    private AVAudioPlayer? _ringbackPlayer;
    private AVAudioPlayer? _messagePlayer;

    private bool _initialized;
    private bool _incomingPlaying;
    private bool _ringbackPlaying;
    private bool _disposed;

    public async Task PlayIncomingRingtoneAsync(
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        await EnsureInitializedAsync(
            cancellationToken);

        if (_incomingPlaying)
        {
            return;
        }

        StopAndReset(
            _ringbackPlayer);

        _incomingPlayer?.Play();

        _incomingPlaying = true;
        _ringbackPlaying = false;
    }

    public async Task PlayOutgoingRingbackAsync(
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        await EnsureInitializedAsync(
            cancellationToken);

        if (_ringbackPlaying)
        {
            return;
        }

        StopAndReset(
            _incomingPlayer);

        _ringbackPlayer?.Play();

        _incomingPlaying = false;
        _ringbackPlaying = true;
    }

    public async Task PlayMessageToneAsync(
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        await EnsureInitializedAsync(
            cancellationToken);

        StopAndReset(
            _messagePlayer);

        _messagePlayer?.Play();
    }

    public Task StopCallSoundsAsync()
    {
        if (_disposed)
        {
            return Task.CompletedTask;
        }

        StopAndReset(
            _incomingPlayer);

        StopAndReset(
            _ringbackPlayer);

        _incomingPlaying = false;
        _ringbackPlaying = false;

        return Task.CompletedTask;
    }

    private async Task EnsureInitializedAsync(
        CancellationToken cancellationToken)
    {
        if (_initialized)
        {
            return;
        }

        await _initializationLock.WaitAsync(
            cancellationToken);

        try
        {
            if (_initialized)
            {
                return;
            }

            ConfigureAudioSession();

            var incomingPath =
                await CopySoundToCacheAsync(
                    "incoming_ringtone.wav",
                    cancellationToken);

            var ringbackPath =
                await CopySoundToCacheAsync(
                    "outgoing_ringback.wav",
                    cancellationToken);

            var messagePath =
                await CopySoundToCacheAsync(
                    "message_tone.wav",
                    cancellationToken);

            _incomingPlayer =
                CreatePlayer(
                    incomingPath,
                    loop: true);

            _ringbackPlayer =
                CreatePlayer(
                    ringbackPath,
                    loop: true);

            _messagePlayer =
                CreatePlayer(
                    messagePath,
                    loop: false);

            _initialized = true;
        }
        finally
        {
            _initializationLock.Release();
        }
    }

    private static void ConfigureAudioSession()
    {
        var session =
            AVAudioSession.SharedInstance();

        session.SetCategory(
            AVAudioSessionCategory.Playback);

        session.SetActive(
            true);
    }

    private static AVAudioPlayer CreatePlayer(
        string filePath,
        bool loop)
    {
        var url =
            NSUrl.FromFilename(
                filePath);

        var player =
            AVAudioPlayer.FromUrl(
                url)
            ?? throw new InvalidOperationException(
                $"Unable to load sound file: {filePath}");

        player.NumberOfLoops =
            loop
                ? -1
                : 0;

        player.PrepareToPlay();

        return player;
    }

    private static async Task<string> CopySoundToCacheAsync(
        string fileName,
        CancellationToken cancellationToken)
    {
        var destination =
            Path.Combine(
                FileSystem.CacheDirectory,
                fileName);

        if (File.Exists(destination))
        {
            return destination;
        }

        await using var source =
            await FileSystem.OpenAppPackageFileAsync(
                fileName);

        await using var output =
            File.Create(destination);

        await source.CopyToAsync(
            output,
            cancellationToken);

        return destination;
    }

    private static void StopAndReset(
        AVAudioPlayer? player)
    {
        if (player is null)
        {
            return;
        }

        try
        {
            player.Stop();
            player.CurrentTime = 0;
        }
        catch
        {
            // Audio errors must not break calling.
        }
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(
            _disposed,
            this);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        StopAndReset(
            _incomingPlayer);

        StopAndReset(
            _ringbackPlayer);

        StopAndReset(
            _messagePlayer);

        _incomingPlayer?.Dispose();
        _ringbackPlayer?.Dispose();
        _messagePlayer?.Dispose();

        _initializationLock.Dispose();
    }
}

#endif