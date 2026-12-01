#!/usr/bin/env bash
# Build dist/BlackScreen.exe from WSL with the C# compiler included in Windows.
set -euo pipefail
cd "$(dirname "$(readlink -f "$0")")"
CSC=/mnt/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe
mkdir -p dist
"$CSC" /nologo /target:winexe /platform:anycpu /optimize+ /warn:4 /warnaserror+ \
  "/out:$(wslpath -w dist)\\BlackScreen.exe" \
  "/win32icon:$(wslpath -w assets/icon.ico)" \
  "/win32manifest:$(wslpath -w windows/app.manifest)" \
  /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll \
  "$(wslpath -w windows/BlackScreen.cs)"
ls -l dist/BlackScreen.exe
