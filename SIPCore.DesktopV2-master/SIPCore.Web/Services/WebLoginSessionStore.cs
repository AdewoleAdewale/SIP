using SIPCore.App.Shared.Services;

namespace SIPCore.Web.Services;

public sealed class WebLoginSessionStore : ILoginSessionStore
{
    public Task SaveAsync(
        PersistedLogin login,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(login);

        cancellationToken.ThrowIfCancellationRequested();

        /*
         * Deliberately do not persist the SIP password in
         * browser storage.
         *
         * A persistent Web login should later use an HttpOnly
         * authentication cookie and a middleware refresh token.
         */
        return Task.CompletedTask;
    }

    public Task<PersistedLogin?> GetAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<PersistedLogin?>(
            null);
    }

    public Task ClearAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.CompletedTask;
    }
}