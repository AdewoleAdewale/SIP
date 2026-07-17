namespace SIPCore.App.Shared.Services;

public interface ILoginSessionStore
{
    Task SaveAsync(
        PersistedLogin login,
        CancellationToken cancellationToken = default);

    Task<PersistedLogin?> GetAsync(
        CancellationToken cancellationToken = default);

    Task ClearAsync(
        CancellationToken cancellationToken = default);
}