param(
 [Parameter(Mandatory=$true)][string]$PjProjectRoot,
 [Parameter(Mandatory=$true)][string[]]$PjsipLibraries
)
$ErrorActionPreference="Stop"
$Root=Resolve-Path (Join-Path $PSScriptRoot "../..")
$includes=@(
 "$PjProjectRoot/pjlib/include","$PjProjectRoot/pjlib-util/include","$PjProjectRoot/pjnath/include",
 "$PjProjectRoot/pjmedia/include","$PjProjectRoot/pjsip/include","$PjProjectRoot/pjsip-apps/src/pjsua2"
) -join ";"
$libs=$PjsipLibraries -join ";"
cmake -S $Root -B "$Root/build/windows-x64-pjsip" -A x64 `
 -DSIPCORE_WITH_PJSIP=ON -DSIPCORE_BUILD_TESTS=ON `
 "-DPJSIP_INCLUDE_DIRS=$includes" "-DPJSIP_LIBRARIES=$libs"
cmake --build "$Root/build/windows-x64-pjsip" --config Release
Copy-Item "$Root/build/windows-x64-pjsip/Release/sipcore_native.dll" "$Root/windows/x64/sipcore_native.dll" -Force
Set-Content "$Root/windows/x64/sipcore_native.mode" "native" -Encoding ascii
Write-Host "Created $Root/windows/x64/sipcore_native.dll"
