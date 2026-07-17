namespace SIPCore.App.Shared.Services;

public sealed class PersistedLogin
{
    public bool RememberMe { get; set; }

    public string Extension { get; set; } =
        string.Empty;

    public string Password { get; set; } =
        string.Empty;

    public string Domain { get; set; } =
        string.Empty;

    public string Transport { get; set; } =
        "UDP";

    public int Port { get; set; } =
        5060;
}