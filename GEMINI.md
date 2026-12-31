# Gemini debugging guide

This repository contains:

- `NativeInput.cs`: Windows native input helpers using `user32.dll`.
- `Program.cs`: command-line entry point and accessibility commands.
- `nexus-accessibility.csproj`: .NET 8 project.
- `web/`: installable PWA companion.

## Debugging

- Run `dotnet restore` before debugging.
- Run `dotnet build -c Debug` for compile and analyzer errors.
- Run `dotnet run -- status` to verify Windows detection, screen size, and cursor position.
- Native input calls require Windows. Do not run or test `SendInput`, key, mouse, or wheel commands on Linux or macOS.
- The Linux build can start and report that native input is unavailable; it must not call Windows APIs.
- Validate PWA changes by serving `web/` over HTTPS or localhost and checking the manifest and service worker.
- For PWA install tests, confirm `manifest.webmanifest`, `icon.svg`, and `sw.js` load with HTTP 200.
- Use `dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true` for the Windows release.
- Use `dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true` for the Linux release.
- Never commit `bin/`, `obj/`, `publish/`, or `release-assets/`; these are ignored build artifacts.
- When changing native input code, verify `Marshal.SizeOf<INPUT>()`, struct layout, virtual-key mappings, and `SendInput` return values.
