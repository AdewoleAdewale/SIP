$ErrorActionPreference = "Stop"
$Root = Resolve-Path (Join-Path $PSScriptRoot "../..")
Push-Location $Root
try {
  cmake --preset windows-x64-stub
  cmake --build --preset windows-x64-stub-release
  $dll = Join-Path $Root "build/windows-x64-stub/Release/sipcore_native.dll"
  $dest = Join-Path $Root "windows/x64/sipcore_native.dll"
  Copy-Item $dll $dest -Force
  Set-Content (Join-Path $Root "windows/x64/sipcore_native.mode") "stub" -Encoding ascii
  & (Join-Path $Root "build/windows-x64-stub/Release/sipcore_native_smoke_test.exe")
  Write-Host "Created $dest"
} finally { Pop-Location }
