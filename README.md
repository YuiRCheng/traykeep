[English](README.md) | [简体中文](README.zh-CN.md)

# TrayKeep

A tiny Windows utility that adds a switch to selected apps: **clicking × or minimizing hides them to the system tray and keeps them running** instead of quitting.

Single exe, .NET Framework 4.x (built into Windows), no installer.

![screenshot](docs/screenshot.png)

## Features

- **Close without quitting**: enable the switch for an app, and clicking its × or minimize button hides the window to the tray while the process keeps running
- **Real quit is still easy**: press `Alt + F4` on a guarded window to actually close the app; or pick "Exit ... (really quit)" from the tray / context menu
- **Custom title bars supported**: special handling for Chromium / Electron apps (whose `titleBarOverlay` buttons don't go through standard `WM_CLOSE`) — × still only hides
- **Per-app tray icons**: each guarded app gets its own tray icon; double-click to restore, right-click to restore / really quit
- **List management**: shows running apps and window titles, with search (app name / exe name / window title) and filters (all / enabled / running / hidden)
- **Restore all hidden windows**: panel button or a custom global hotkey
- **More**: launch-at-sign-in toggle, English/Chinese UI, dark/light theme; the manager's own × also only hides to the tray (double-click the tray icon to reopen)
- Config is stored in `%APPDATA%\AppTrayManager\config.json`; no network functionality whatsoever

## Requirements

- Windows 10 / 11 (x64)
- .NET Framework 4.x (built into Windows, no install needed)
- No installation — run the single `AppTrayManager.exe`

## Usage

1. Download `AppTrayManager.exe` from the repo root (or build it yourself, see below) and double-click to run
2. Open the app you want to guard (or click "Add program…" at the bottom left to pick an exe)
3. Turn on the "background guard" switch for that app in the list
4. Now click its × or minimize → the window disappears, its icon appears in the tray, and the process keeps running
5. Double-click the tray icon to restore the window; right-click → "Exit xxx (really quit)"
6. Optional: set a global hotkey for "restore all hidden windows"; enable "start with Windows"

## How it works & security notes (please read)

To turn another process's "close" into "hide", TrayKeep does what other close-to-tray tools do: inject a tiny native DLL into the target process.

- The injected DLL is [`src/HiderHook.c`](src/HiderHook.c) (built as `HiderHook64.dll`, ~220 KB, also embedded in the exe and extracted to `%APPDATA%\AppTrayManager\` on first use)
- It does one thing: replace the target top-level window's window procedure with `SetWindowLongPtrW(GWLP_WNDPROC)`, intercept `WM_CLOSE`, `WM_SYSCOMMAND` (`SC_CLOSE` / `SC_MINIMIZE`) and non-client `HTCLOSE` / `HTMINBUTTON` clicks, and turn them into `ShowWindow(SW_HIDE)`
- Restoring the window, really quitting, or exiting the manager all unhook it; the DLL also watches the manager's named mutex `Local\AppTrayManagerRunning` and restores the window procedure automatically if the manager is gone
- **Only affects apps you explicitly enabled in the list**; everything else is untouched

**About antivirus software**: because it does "open another process → load a DLL via remote thread → hook the window procedure", Windows Defender or other AV may flag or block it — a common trait of all close-to-tray / injection tools. All source code is in this repo (a C# manager + a few dozen lines of C for the DLL); read it first, then build your own copy with `build.ps1`.

Other limitations:

- 64-bit apps only (32-bit processes show "32-bit apps not supported yet" in the list)
- If the target app runs as administrator, TrayKeep must also run as administrator to inject successfully
- Protected / anti-cheat apps will reject injection or misbehave — do not use it on those

## Build from source

The built-in `csc.exe` is enough — no Visual Studio needed:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Output: `dist\AppTrayManager.exe` (with `app.ico` embedded as the app icon and `HiderHook64.dll` as a resource).

`HiderHook64.dll` is included in the repo. If you modify `src\HiderHook.c`, rebuild it (x64) with [zig](https://ziglang.org/):

```powershell
cd src
zig cc -target x86_64-windows-gnu -shared -O2 -o HiderHook64.dll HiderHook.c
```

Any C compiler that produces a 64-bit Windows DLL works too (must export the `Install` symbol).

## Project layout

```
traykeep/
├─ src/
│  ├─ AppTrayManager.cs   # all manager logic: window scanning, rules, tray, hotkeys, UI
│  ├─ HiderHook.c         # window-procedure hook injected into target processes (C source)
│  ├─ HiderHook64.dll     # its build output (also embedded in the exe)
│  ├─ app.ico             # app icon
│  └─ app-128.png         # icon source image
├─ build.ps1              # build with the built-in csc
├─ docs/screenshot.png
└─ LICENSE (MIT)
```

## License

[MIT](LICENSE)
