# SIPCore Authentication & Dashboard Milestone

## Authentication flow
- Only `/login` is rendered before authentication.
- Direct navigation to protected pages is redirected to `/login`.
- The sidebar, top bar, registration status and feature navigation render only after both middleware authentication and native PBX registration succeed.
- Successful login waits for the PJSIP registration state to become `Registered` before opening the workspace.
- Sign out unregisters the SIP account, clears the application session and returns to the login page.

## Dashboard
The root dashboard now loads independent sections so one unavailable endpoint does not block the whole workspace:
- Native telephony status and active call state
- WorkDesk totals and priority tasks
- Meetings and active-meeting count
- Accessible and online contacts
- Connected business-email accounts
- Quick actions for calls, messaging, tasks, meetings, email and contacts

## Notes
The production Windows PJSIP DLL remains at `native/windows/x64/sipcore_native.dll` and is preserved in this package.
