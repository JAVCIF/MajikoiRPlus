#!/bin/sh
# Builds MajiLauncher.x86_64 with the "Linux" export preset.
# Usage: ./build_launcher_linux.sh /path/to/Godot_v4.7.1-stable_mono_linux.x86_64
# (or set GODOT to that path first). Needs Godot 4.7.1 .NET with its export templates.
set -e
GODOT_EXE="${1:-$GODOT}"
if [ -z "$GODOT_EXE" ]; then
    echo "Give the Godot .NET editor: ./build_launcher_linux.sh /path/to/Godot_v4.7.1-stable_mono_linux.x86_64"
    exit 1
fi

PROJECT="$(cd "$(dirname "$0")" && pwd)"
OUT="$PROJECT/../build/MajiLauncher-linux"
mkdir -p "$OUT"
if ! "$GODOT_EXE" --headless --path "$PROJECT" --export-release "Linux" "$OUT/MajiLauncher.x86_64"; then
    echo "Export failed. Check the export templates are installed (Editor > Manage Export Templates) and that a \"Linux\" export preset exists."
    exit 1
fi

chmod +x "$OUT/MajiLauncher.x86_64"
echo "Built: $OUT/MajiLauncher.x86_64"
