# Nexus Accessibility

A Windows desktop accessibility input companion built from `NativeInput.cs`, plus an installable PWA companion.

## Build

```powershell
dotnet restore
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
dotnet publish -c Release -r linux-x64 --self-contained true
```

## Run

```powershell
.\bin\Release\net8.0\win-x64\publish\nexus-accessibility.exe status
```

Native input is Windows-only. The PWA in `web/` is an installable companion and cannot invoke Windows `SendInput` from a browser.

## PWA

Serve `web/` over HTTPS (or localhost), then use the browser's **Install** or **Add to Home screen** option.
