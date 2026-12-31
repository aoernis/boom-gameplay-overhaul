#!/bin/sh
# Builds Boom.dll into mod/, which the game loads through a symlink in Documents/Timberborn/Mods.
set -e
cd "$(dirname "$0")"
dotnet build -c Release --nologo -v quiet
cp bin/Release/netstandard2.1/Boom.dll mod/
