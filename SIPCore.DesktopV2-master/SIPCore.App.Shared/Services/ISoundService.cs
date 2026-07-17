namespace SIPCore.App.Shared.Services;

public interface ISoundService
{
    Task PlayIncomingRingtoneAsync(
        CancellationToken cancellationToken = default);

    Task PlayOutgoingRingbackAsync(
        CancellationToken cancellationToken = default);

    Task PlayMessageToneAsync(
        CancellationToken cancellationToken = default);

    Task StopCallSoundsAsync();
}