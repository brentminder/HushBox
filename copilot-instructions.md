# Copilot CLI — Agent Instructions

## Workspace Overview

This is `d:\dev` — a personal development workspace on Windows containing multiple independent projects. Each project has its own repository, build system, and conventions.

### Projects

| Directory | Description | Tech Stack |
|-----------|-------------|------------|
| `Homepage/` | Personal homepage web application | .NET 10, Blazor, SQLite |
| `MasterProbater/` | Estate planning application | .NET, Blazor |
| `Supometer/` | Supersport metering/docs application | .NET, Blazor |
| `vidpub/` | Video publishing tool | .NET 10, WinForms, WebView2 |
| `voxdrop/` | Voice drop application | .NET |
| `BrentPlaysWords/` | Word game application | .NET 10 |
| `ai/ComfyUI/` | Stable Diffusion image generation | Python, ComfyUI |
| `DevMinion/` | Legacy .NET project | .NET Framework |
| `GoogleApi-master/` | Google API wrapper | .NET |
| `claude-code-source-code/` | Claude Code CLI leaked source (read-only reference) | TypeScript, Bun |

## General Conventions

- **OS**: Windows — use command or PowerShell, not bash. Use backslash paths (`\`)
- **Primary language**: C# / .NET across most projects
- **IDE**: Visual Studio 2026 (solution files present)
- **Git**: Each project folder has its own `.git` repository

## Within Each Project
- use existing styles from existing pages
- follow repo patterns (eg, mongodb sql in azure funcs)

## Coding Standards
- use latest / best practices for .net c# coding
-- use var x = 12; instead of int x = 12;
-- use """ or $""" 
-- use namespace x; instead of braces: namespace x{}


## Homepage Project (Primary)

The `Homepage/` project is the main active project. Structure:

| Directory | Purpose |
|-----------|---------|
| `0-Doco/` | Documentation |
| `1-Common/` | Shared library (`HomepageCommon.csproj`) |
| `2-Console/` | Console application |
| `3-Admin/` | Blazor admin interface (`HomepageAdmin.csproj`) |
| `4-Api/` | REST API (`Homepage.csproj`) |
| `5-Tests/` | Unit tests (`HomepageApi.Tests.csproj`) |
| `6-SysAdmin/` | System admin tool (`HomepageSysAdmin.csproj`) |
| `7-Homepage-json-backups/` | JSON backup files |

### Homepage Build & Run
- **Before Making Code Changes: Make sure the solution builds w/o error. If not, do not proceed and notify why.
- **Solution**: `Homepage.sln` (Visual Studio 2026)
- **Framework**: .NET 10.0
- **Build**: `dotnet build Homepage.sln` or `dotnet build 4-Api\Homepage.csproj`
- **Test**: `dotnet test 5-Tests\HomepageApi.Tests.csproj`
- **Publish Admin**: `dotnet publish 3-Admin\HomepageAdmin.csproj -c Release`
- **Don't return success until solution builds w/o errors

## Working with This Workspace

1. **Navigate to the correct project folder** before running any commands — each project is independent
2. **Check for existing `copilot-instructions.md`** in subproject `.github/` folders for project-specific guidance
3. **Use `dotnet` CLI** for .NET projects — restore, build, test, run
4. **PowerShell scripts** exist in `_tools/` for backup and utility tasks
5. **Backup strategy**: `_Backup.bat` and timestamped zip files (`zHomepage-YYYY-MM-DD-HHMM.zip`)

## Terminal Management

- Use `initial_wait: 120` for .NET builds and tests
- Use background mode (`mode: "async"`) for long-running dev servers

