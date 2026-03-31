# ExplorerTabProfiles

`ExplorerTabProfiles` is a Windows desktop app for saving named File Explorer tab layouts and launching them again later with native Windows 11 Explorer tabs.

It is built as a WPF app on `.NET 9` and focuses on a workflow that Windows Explorer still does not provide out of the box: reusable tab profiles for projects, references, and folder workspaces.

## Features

- Save named Explorer profiles made of one or more windows and tabs
- Import the tabs from your currently open Explorer windows
- Relaunch saved profiles into native Windows 11 File Explorer
- Assign profile icons for quick visual identification
- Bind launch and add shortcuts, including Explorer-only variants
- Keep settings, profiles, logs, and custom icons in a local `app-data` folder for portable use

## Project Structure

- `ExplorerTabProfilesApp/` - main WPF application
- `publish-portable.ps1` - builds a portable self-contained zip
- `NuGet.Config` - local NuGet configuration for restores

## Requirements

- Windows 11 with File Explorer tabs
- .NET 9 SDK for building from source

## Build

```powershell
dotnet build .\ExplorerTabProfilesApp\ExplorerTabProfilesApp.csproj
```

## Portable Publish

```powershell
.\publish-portable.ps1
```

The portable build is written to `PortableBuild/` and keeps user data beside the executable.

## Why This Exists

Windows 11 can restore the last Explorer session, but it does not offer a clean way to save multiple named tab layouts and reopen them on demand. This project fills that gap while staying with the native Explorer tab experience.
