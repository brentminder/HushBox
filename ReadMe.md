# HushBox

HushBox is a small Windows utility to quickly mute your system audio for a short duration (30s, 60s, 90s, 120s) or extend an existing mute by +1s, +5s, or +30s. Built with WinForms and .NET 10.

Features:
- Big buttons for quick mute durations
- +1s, +5s, and +30s buttons to extend an active mute
- Theme selection from the window menu
- Global hotkeys: F9 toggles mute; F10 cancels active timer
- Minimizes to the taskbar; closing exits the app
- Restores previous volume level and mute state when the timer ends

Build
1. Install the .NET 10 SDK.
2. dotnet build

Run
Open the project in Visual Studio or run `dotnet run --project HushBox`.
