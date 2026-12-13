#!/bin/sh
printf '\033c\033]0;%s\a' MajiLauncher
base_path="$(dirname "$(realpath "$0")")"
"$base_path/MajiLauncher-Android.x86_64" "$@"
