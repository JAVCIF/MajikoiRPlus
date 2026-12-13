#!/bin/sh
set -e
DIR="$(cd "$(dirname "$0")" && pwd)"
APPS="$HOME/.local/share/applications"
ICONS="$HOME/.local/share/icons/hicolor/256x256/apps"
mkdir -p "$APPS" "$ICONS"
cp "$DIR/MajiLauncher.png" "$ICONS/majilauncher.png"
chmod +x "$DIR/MajiLauncher-Linux.x86_64"
cat > "$APPS/majilauncher.desktop" <<EOF
[Desktop Entry]
Type=Application
Name=MajiLauncher
Exec="$DIR/MajiLauncher-Linux.x86_64"
Path=$DIR
Icon=majilauncher
Terminal=false
Categories=Game;
StartupWMClass=MajiLauncher
EOF
update-desktop-database "$APPS" 2>/dev/null || true
gtk-update-icon-cache "$HOME/.local/share/icons/hicolor" 2>/dev/null || true
echo "Added MajiLauncher to your applications menu."
