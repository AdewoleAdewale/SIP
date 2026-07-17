# SIPCore.Native 0.1.0

Reusable C++17 telephony engine with a stable C ABI for .NET P/Invoke, JNI, Swift and future clients.

## Validate the toolchain first (no PJSIP)
Windows, from **x64 Native Tools PowerShell for VS 2022**:

```powershell
cd native
./scripts/windows/build-stub.ps1
```

This produces `windows/x64/sipcore_native.dll` and runs the ABI smoke test. The stub has no real SIP or audio; it validates loading, JSON state and managed integration.

## Production Windows build
First compile pjproject/PJSUA2 as **Release x64 with v143**. Do not build legacy WP8 sample projects. Collect the complete set of generated `.lib` paths, then run:

```powershell
./scripts/windows/build-pjsip.ps1 -PjProjectRoot C:\src\pjproject -PjsipLibraries @(
  'C:\src\pjproject\pjsip-apps\lib\pjsua2-lib-....lib',
  'C:\src\pjproject\pjsip\lib\pjsua-lib-....lib'
  # add every required PJSIP, PJMEDIA, PJNATH, PJLIB and codec library
)
```

The exact library names are revision/configuration dependent, so the script requires full paths rather than guessing them.

## Mac Catalyst
All linked PJSIP static libraries must themselves be compiled for the `macabi` target. A regular macOS, iOS-device or iOS-simulator archive cannot be mixed into a Catalyst dylib. Run `scripts/macos/build-pjsip.sh` on a Mac after setting `PJSIP_INCLUDE_DIRS` and `PJSIP_LIBRARIES`.

## Native outputs
- Windows: `windows/x64/sipcore_native.dll`
- Mac Catalyst: `maccatalyst/libsipcore_native.dylib`

## ABI contract
See `include/sipcore_native.h`. Never expose C++ classes through the public boundary. Add new functions without changing existing signatures; bump the semantic version when behavior or ABI changes.
