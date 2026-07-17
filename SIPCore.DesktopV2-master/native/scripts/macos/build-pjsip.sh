#!/usr/bin/env bash
set -euo pipefail
# Usage: PJSIP_INCLUDE_DIRS='a;b;c' PJSIP_LIBRARIES='x.a;y.a' ./build-pjsip.sh
: "${PJSIP_INCLUDE_DIRS:?Set PJSIP_INCLUDE_DIRS as a semicolon-separated list}"
: "${PJSIP_LIBRARIES:?Set PJSIP_LIBRARIES as a semicolon-separated list}"
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
cmake -S "$ROOT" -B "$ROOT/build/maccatalyst-arm64-pjsip" -G Ninja \
 -DCMAKE_BUILD_TYPE=Release -DCMAKE_SYSTEM_NAME=iOS -DCMAKE_OSX_SYSROOT=macosx \
 -DCMAKE_OSX_ARCHITECTURES=arm64 -DCMAKE_C_FLAGS="-target arm64-apple-ios15.0-macabi" \
 -DCMAKE_CXX_FLAGS="-target arm64-apple-ios15.0-macabi" \
 -DCMAKE_SHARED_LINKER_FLAGS="-target arm64-apple-ios15.0-macabi" \
 -DSIPCORE_WITH_PJSIP=ON -DSIPCORE_BUILD_TESTS=OFF \
 "-DPJSIP_INCLUDE_DIRS=$PJSIP_INCLUDE_DIRS" "-DPJSIP_LIBRARIES=$PJSIP_LIBRARIES"
cmake --build "$ROOT/build/maccatalyst-arm64-pjsip"
cp "$ROOT/build/maccatalyst-arm64-pjsip/libsipcore_native.dylib" "$ROOT/maccatalyst/libsipcore_native.dylib"
echo "Created $ROOT/maccatalyst/libsipcore_native.dylib"
