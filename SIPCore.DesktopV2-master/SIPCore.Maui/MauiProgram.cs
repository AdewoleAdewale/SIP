using Microsoft.Extensions.Logging;
using SIPCore.App.Shared;
using SIPCore.App.Shared.Services;
using SIPCore.App.Shared.Telephony;
using SIPCore.Maui.Services;
using SIPCore.Maui.Telephony;

namespace SIPCore.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder.UseMauiApp<App>();

        builder.Services.AddMauiBlazorWebView();

        builder.Services.AddSingleton<AppState>();

        builder.Services.AddSingleton<
            ILoginSessionStore,
            MauiLoginSessionStore>();

#if WINDOWS
        builder.Services.AddSingleton<
            ISoundService,
            WindowsSoundService>();
#elif IOS || MACCATALYST
builder.Services.AddSingleton<
    ISoundService,
    AppleSoundService>();
#endif

        builder.Services.AddSingleton<
            ISipPhoneService,
            SipCoreNativePhoneService>();

        builder.Services.AddSingleton<
            CallHistoryService>();

        builder.Services.AddSingleton<MainPage>();

        builder.Services.AddScoped(
            _ => new HttpClient
            {
                BaseAddress =
                    new Uri("https://softworks-us.org/")
            });

        builder.Services.AddScoped<SipCoreApiClient>();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}