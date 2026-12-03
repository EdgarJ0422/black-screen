# Black Screen

Covers the screen in pure black so OLED pixels turn off while the computer keeps running.

Exit with **Esc** or a **double-click / double-tap**. Moving the mouse does nothing.

## Windows

Run `BlackScreen.exe`. It covers every monitor, hides the cursor, and keeps the PC awake until you exit.
No install, no settings, no network access. To remove it, delete the file.

Other windows, such as a windowed game, can sit on top of the black screen. Press **T** to keep the
black screen on top of everything instead; press **T** again to switch back.

Build from WSL: `./build.sh` writes `dist/BlackScreen.exe` using the C# compiler included in Windows.

### If Smart App Control blocks the .exe

Smart App Control refuses unsigned apps and has no allow list. Run the script version instead: keep
`windows/BlackScreen.ps1` and `windows/BlackScreen.cs` in one folder and make a shortcut with this target
(fix the path):

`powershell -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File "C:\path\to\BlackScreen.ps1"`

It compiles the same C# source in memory each time it starts, so there is no new .exe to block.

- It does not lock the PC.
- Closing the lid or pressing the power button still sleeps it.
- Windows notifications can appear on top. Turn on Do Not Disturb to avoid them.

## Any other device

Open <https://edgarj0422.github.io/black-screen/> and install it:

- Chrome or Edge: the install icon in the address bar
- Android: menu, then Add to Home screen
- iPhone / iPad: Share, then Add to Home Screen

It works offline after the first load. iOS may still show the home bar.

## Icons

`python3 assets/make_icons.py` (needs Pillow).
