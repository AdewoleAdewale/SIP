# SIPCore Desktop/Web – Branding and Calls Milestone

Implemented from the supplied current solution:

- Official SIPCore logo in the desktop sidebar, login screen and web favicon.
- MAUI app icon and splash assets generated from the supplied official logo.
- Desktop-oriented extension login with PBX transport and port fields.
- Middleware login occurs before native registration.
- Full Calls workspace wired to `ISipPhoneService`.
- Dial pad, recent-call selection, registration status, active/incoming call presentation, answer, hang up, mute, hold/resume and DTMF.
- Explicit simulation/native engine indicator.
- `sipcore_native.mode` is written as `stub` by `build-stub.ps1` and `native` by `build-pjsip.ps1`.
- MAUI copies the DLL/dylib and engine-mode marker to its output.

## Current telephony status

The included Windows DLL remains the stub unless you successfully run `build-pjsip.ps1`. The interface is now fully wired, but a stub DLL simulates registration/call state and carries no SIP traffic or audio.

## Build note

Delete `.vs`, `bin` and `obj` after replacing your local folder, then restore and rebuild. The uploaded package excludes generated caches.
