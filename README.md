# Aion Config Profiles

A small Windows app that saves profiles of Aion's `system.cfg` and `SystemOptionGraphics.cfg`, applies one, and locks `system.cfg` so the game can't change it.

## Build

Run `build.cmd`. It uses the C# compiler that comes with Windows and makes `AionConfigProfiles.exe`.

## Use

1. Close the game.
2. Open the app. Windows asks for administrator permission.
3. If the game is not in `C:\Games\Origin`, press **Change folder**.
4. Pick a profile and press **Apply and lock**.

## Profiles

The `profiles` folder holds ready-made profiles for 1920x1080. To use one, copy its folder into `%APPDATA%\AionCfgManager\profiles`.

The `starter` folder holds the profiles built into the app. They use 1920x1200, except Max FPS, which uses 1280x800.

## system.cfg format

Lines end with CRLF. Blank lines and lines starting with `--` are plain text. In every other line, each byte is XORed with `0xFF`.
