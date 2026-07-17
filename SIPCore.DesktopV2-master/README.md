# SIPCore Desktop & Web — Milestone 1

This solution is the foundation for the official SIPCore Windows, macOS/iOS and Web clients. It is based on the Android Kotlin API contracts in `SIPCore(5).zip`, not on the partner portal.

## Projects

- `SIPCore.App.Shared`: shared Razor pages, DTOs, API client, application state and SIP abstraction.
- `SIPCore.Maui`: .NET MAUI Blazor Hybrid host for Windows, Mac Catalyst and iOS.
- `SIPCore.Web`: Blazor Web App host using the same shared UI.

## Included now

- Extension login flow and company-context resolution.
- Shared desktop shell and responsive navigation.
- Calls/dial-pad UI with an `ISipPhoneService` boundary.
- Contacts and cross-company federation permissions.
- Direct messaging endpoints and conversation UI.
- WorkDesk dashboard/tasks/details/create/update/comment/status/approval/checklist/report endpoints.
- FusionPBX-backed meeting endpoints and UI.
- Business Email account/message/send/sync/reply/forward/draft/move/copy/delete/attachment/AI endpoint client.
- AI and administration starting screens.
- Complete Kotlin endpoint inventory in `docs/KOTLIN_ENDPOINT_INVENTORY.txt`.

## Important telephony note

The shared UI does not embed Android's Java PJSUA2 binaries. `DevelopmentSipPhoneService` keeps the solution runnable while preserving the correct architecture. Production calling requires native PJSIP libraries compiled for Windows and Apple targets, implemented behind `ISipPhoneService`. Do not ship with the development service.

## Visual Studio

1. Install Visual Studio 2022 with `.NET MAUI`, `ASP.NET and web development`, and the .NET 9 SDK/workloads.
2. Open `SIPCore.Desktop.sln`.
3. Restore NuGet packages.
4. Set `SIPCore.Web` to test the shared web interface, or `SIPCore.Maui` for Windows/Apple.
5. The MAUI host page is `SIPCore.Maui/wwwroot/index.html` and its selector matches `#app` in `MainPage.xaml`.

The package was created in an environment without the .NET SDK, so run a restore/build in Visual Studio and report any compiler output verbatim for the next correction pass.


## SIPCore.Native
See `native/README.md`. Build the stub first to validate the ABI, then link a matching PJSUA2 build for production telephony.
