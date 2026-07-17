# SIPCore Desktop/Web Milestone 4 Foundation

This foundation separates authentication from the authenticated application shell.

- `Login.razor` uses `LoginLayout` and does not initialize call history.
- `MainLayout` contains no navigation lifecycle loops.
- `AuthenticationRedirect` protects authenticated routes after first render.
- `CallHistoryService` initializes only from the Calls page.
- MAUI `MainPage` performs no startup I/O or service initialization.
- Media JavaScript is temporarily excluded from host startup and can be restored after authentication is verified.
- Web detailed circuit errors are enabled for development.
