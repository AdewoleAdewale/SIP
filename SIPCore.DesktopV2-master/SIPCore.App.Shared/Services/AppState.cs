using SIPCore.App.Shared.Models;

namespace SIPCore.App.Shared.Services;

public sealed class AppState
{
    public SipSession Session { get; private set; } = new();
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(Session.Extension) && Session.Registered;
    public event Action? OnChange;

    public void SetSession(SipSession session)
    {
        Session = session;
        Notify();
    }

    public void SetCompanyFromExtension(ExtensionDto dto)
    {
        Session.CompanyId = dto.CompanyId;
        Session.CompanyName = dto.CompanyName;
        Session.DisplayName = dto.Name;
        Notify();
    }

    public void Logout()
    {
        Session = new();
        Notify();
    }

    private void Notify() => OnChange?.Invoke();
}
