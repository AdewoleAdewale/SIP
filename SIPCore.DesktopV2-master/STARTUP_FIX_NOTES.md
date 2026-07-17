# SIPCore Web and MAUI startup correction

## Corrected

- Login now uses `LoginLayout`, so it cannot be hidden or redirected by `MainLayout`.
- `MainLayout` only protects authenticated application pages and performs redirect after first render.
- MAUI now registers `MainPage` and `CallHistoryService`, both required by constructor injection.
- MAUI `HttpClient` and `SipCoreApiClient` are registered for the application lifetime.
- Shared media JavaScript is referenced through the correct Razor Class Library path.
- Windows MAUI now writes the real unhandled exception to the Visual Studio Debug output.

## Clean rebuild

From the solution folder in PowerShell:

```powershell
Get-ChildItem -Path . -Directory -Recurse -Force |
    Where-Object { $_.Name -in @('bin','obj') } |
    Remove-Item -Recurse -Force -ErrorAction SilentlyContinue

dotnet restore
dotnet build
```

Run `SIPCore.Web` first. An unauthenticated request to `/` redirects to `/login`. Then run `SIPCore.Maui` with the Windows target.
