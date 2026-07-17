#if WINDOWS

using SIPCore.App.Shared.Services;
using Windows.Media.Core;
using Windows.Media.Playback;

namespace SIPCore.Maui.Services;

public sealed class WindowsSoundService :
    ISoundService,
    IDisposable
{
    private const string IncomingRingtoneFile =
        "incoming_ringtone.wav";

    private const string OutgoingRingbackFile =
        "outgoing_ringback.wav";

    private const string MessageToneFile =
        "message_tone.wav";

    private readonly SemaphoreSlim _initializationLock =
        new(1, 1);

    private readonly MediaPlayer _incomingPlayer =
        CreateMediaPlayer(
            MediaPlayerAudioCategory.Communications);

    private readonly MediaPlayer _ringbackPlayer =
        CreateMediaPlayer(
            MediaPlayerAudioCategory.Communications);

    private readonly MediaPlayer _messagePlayer =
        CreateMediaPlayer(
            MediaPlayerAudioCategory.SoundEffects);

    private bool _initialized;
    private bool _incomingPlaying;
    private bool _ringbackPlaying;
    private bool _disposed;

    public WindowsSoundService()
    {
        AttachDiagnostics(
            _incomingPlayer,
            "Incoming ringtone");

        AttachDiagnostics(
            _ringbackPlayer,
            "Outgoing ringback");

        AttachDiagnostics(
            _messagePlayer,
            "Message tone");
    }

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

        StopAndReset(
            _incomingPlayer);

        System.Diagnostics.Debug.WriteLine(
            "Playing SIPCore incoming ringtone.");

        _incomingPlayer.Play();

        _incomingPlaying =
            true;

        _ringbackPlaying =
            false;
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

        StopAndReset(
            _ringbackPlayer);

        System.Diagnostics.Debug.WriteLine(
            "Playing SIPCore outgoing ringback.");

        _ringbackPlayer.Play();

        _incomingPlaying =
            false;

        _ringbackPlaying =
            true;
    }

    public async Task PlayMessageToneAsync(
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        await EnsureInitializedAsync(
            cancellationToken);

        StopAndReset(
            _messagePlayer);

        System.Diagnostics.Debug.WriteLine(
            "Playing SIPCore message tone.");

        _messagePlayer.Play();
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

        _incomingPlaying =
            false;

        _ringbackPlaying =
            false;

        System.Diagnostics.Debug.WriteLine(
            "Stopped SIPCore call sounds.");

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

            var incomingPath =
                await CopySoundToCacheAsync(
                    IncomingRingtoneFile,
                    cancellationToken);

            var ringbackPath =
                await CopySoundToCacheAsync(
                    OutgoingRingbackFile,
                    cancellationToken);

            var messagePath =
                await CopySoundToCacheAsync(
                    MessageToneFile,
                    cancellationToken);

            ConfigurePlayer(
                _incomingPlayer,
                incomingPath,
                loop: true);

            ConfigurePlayer(
                _ringbackPlayer,
                ringbackPath,
                loop: true);

            ConfigurePlayer(
                _messagePlayer,
                messagePath,
                loop: false);

            _initialized =
                true;

            System.Diagnostics.Debug.WriteLine(
                "SIPCore Windows sound service initialized.");
        }
        catch (Exception exception)
        {
            System.Diagnostics.Debug.WriteLine(
                $"SIPCore sound initialization failed: {exception}");

            throw;
        }
        finally
        {
            _initializationLock.Release();
        }
    }

    private static MediaPlayer CreateMediaPlayer(
        MediaPlayerAudioCategory category)
    {
        return new MediaPlayer
        {
            AudioCategory = category,
            AutoPlay = false,
            Volume = 1.0,
            IsLoopingEnabled = false
        };
    }

    private static void ConfigurePlayer(
        MediaPlayer player,
        string filePath,
        bool loop)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "The SIPCore sound file was not found.",
                filePath);
        }

        var fileUri =
            new Uri(
                filePath,
                UriKind.Absolute);

        player.IsLoopingEnabled =
            loop;

        player.Source =
            MediaSource.CreateFromUri(
                fileUri);

        System.Diagnostics.Debug.WriteLine(
            $"SIPCore sound loaded: {fileUri}");
    }

    private static async Task<string> CopySoundToCacheAsync(
        string fileName,
        CancellationToken cancellationToken)
    {
        var cacheDirectory =
            FileSystem.CacheDirectory;

        Directory.CreateDirectory(
            cacheDirectory);

        var destination =
            Path.Combine(
                cacheDirectory,
                fileName);

        System.Diagnostics.Debug.WriteLine(
            $"Opening packaged SIPCore sound: {fileName}");

        await using var source =
            await FileSystem.OpenAppPackageFileAsync(
                fileName);

        await using var output =
            new FileStream(
                destination,
                FileMode.Create,
                FileAccess.Write,
                FileShare.Read);

        await source.CopyToAsync(
            output,
            cancellationToken);

        await output.FlushAsync(
            cancellationToken);

        if (!File.Exists(destination))
        {
            throw new FileNotFoundException(
                "The SIPCore sound could not be copied to cache.",
                destination);
        }

        var length =
            new FileInfo(destination).Length;

        if (length <= 0)
        {
            throw new InvalidDataException(
                $"The SIPCore sound file is empty: {destination}");
        }

        System.Diagnostics.Debug.WriteLine(
            $"SIPCore sound copied to: {destination} ({length} bytes)");

        return destination;
    }

    private static void AttachDiagnostics(
        MediaPlayer player,
        string label)
    {
        player.MediaOpened +=
            (_, _) =>
                System.Diagnostics.Debug.WriteLine(
                    $"{label} opened successfully.");

        player.MediaEnded +=
            (_, _) =>
                System.Diagnostics.Debug.WriteLine(
                    $"{label} playback ended.");

        player.MediaFailed +=
            (_, args) =>
                System.Diagnostics.Debug.WriteLine(
                    $"{label} failed: {args.ErrorMessage}");
    }

    private static void StopAndReset(
        MediaPlayer player)
    {
        try
        {
            player.Pause();

            player.PlaybackSession.Position =
                TimeSpan.Zero;
        }
        catch (Exception exception)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Unable to stop/reset SIPCore sound: {exception.Message}");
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

        StopAndReset(
            _incomingPlayer);

        StopAndReset(
            _ringbackPlayer);

        StopAndReset(
            _messagePlayer);

        _disposed =
            true;

        _incomingPlayer.Dispose();
        _ringbackPlayer.Dispose();
        _messagePlayer.Dispose();

        _initializationLock.Dispose();
    }
}

#endif
