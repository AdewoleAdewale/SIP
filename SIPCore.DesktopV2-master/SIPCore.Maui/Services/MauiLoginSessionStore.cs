using System.Text.Json;
using Microsoft.Maui.Storage;
using SIPCore.App.Shared.Services;

namespace SIPCore.Maui.Services;

public sealed class MauiLoginSessionStore :
    ILoginSessionStore
{
    private const string StorageKey =
        "sipcore.persisted-login.v1";

    private static readonly JsonSerializerOptions
        JsonOptions =
            new(JsonSerializerDefaults.Web);

    public async Task SaveAsync(
        PersistedLogin login,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(login);

        cancellationToken
            .ThrowIfCancellationRequested();

        var json =
            JsonSerializer.Serialize(
                login,
                JsonOptions);

        await SecureStorage.Default.SetAsync(
            StorageKey,
            json);
    }

    public async Task<PersistedLogin?> GetAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken
            .ThrowIfCancellationRequested();

        try
        {
            var json =
                await SecureStorage.Default.GetAsync(
                    StorageKey);

            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            return JsonSerializer
                .Deserialize<PersistedLogin>(
                    json,
                    JsonOptions);
        }
        catch
        {
            SecureStorage.Default.Remove(
                StorageKey);

            return null;
        }
    }

    public Task ClearAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken
            .ThrowIfCancellationRequested();

        try
        {
            SecureStorage.Default.Remove(
                StorageKey);
        }
        catch
        {
            // Logout should still complete.
        }

        return Task.CompletedTask;
    }
}