#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
cmake -S "$ROOT" -B "$ROOT/build/macos-arm64-stub" -G Ninja -DCMAKE_BUILD_TYPE=Release -DCMAKE_OSX_ARCHITECTURES=arm64 -DSIPCORE_WITH_PJSIP=OFF
cmake --build "$ROOT/build/macos-arm64-stub"
cp "$ROOT/build/macos-arm64-stub/libsipcore_native.dylib" "$ROOT/maccatalyst/libsipcore_native.dylib"
"$ROOT/build/macos-arm64-stub/sipcore_native_smoke_test"
echo "Created $ROOT/maccatalyst/libsipcore_native.dylib"
