using SIPCore.App.Shared;
using SIPCore.App.Shared.Services;
using SIPCore.App.Shared.Telephony;
using SIPCore.Web.Components;
using SIPCore.Web.Services;

var builder =
    WebApplication.CreateBuilder(args);

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<AppState>();

builder.Services.AddScoped<
    ILoginSessionStore,
    WebLoginSessionStore>();

builder.Services.AddSingleton<
    ISipPhoneService,
    DevelopmentSipPhoneService>();

builder.Services.AddSingleton<
    CallHistoryService>();

builder.Services.AddScoped(
    _ =>
    {
        var baseUrl =
            builder.Configuration[
                "SipCore:BaseApiUrl"]
            ?? "https://softworks-us.org/";

        return new HttpClient
        {
            BaseAddress =
                new Uri(baseUrl)
        };
    });

builder.Services.AddScoped<
    SipCoreApiClient>();


var app =
    builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(
        "/Error");

    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(
            SIPCore.App.Shared.Routes)
        .Assembly);

app.Run();