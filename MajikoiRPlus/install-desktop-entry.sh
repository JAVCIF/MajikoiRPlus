#!/bin/sh
set -e
DIR="$(cd "$(dirname "$0")" && pwd)"
APPS="$HOME/.local/share/applications"
ICONS="$HOME/.local/share/icons/hicolor/256x256/apps"
mkdir -p "$APPS" "$ICONS"
cp "$DIR/MajikoiRPlus.png" "$ICONS/majikoirplus.png"
chmod +x "$DIR/MajikoiRPlus-Linux.x86_64"
cat > "$APPS/majikoirplus.desktop" <<EOF
[Desktop Entry]
Type=Application
Name=MajikoiRPlus
Exec="$DIR/MajikoiRPlus-Linux.x86_64"
Path=$DIR
Icon=majikoirplus
Terminal=false
Categories=Game;
StartupWMClass=MajikoiRPlus
EOF
update-desktop-database "$APPS" 2>/dev/null || true
gtk-update-icon-cache "$HOME/.local/share/icons/hicolor" 2>/dev/null || true
echo "Added MajikoiRPlus to your applications menu."
