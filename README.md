# Macro App

A simple Windows Forms application for automating keyboard key presses with customizable timing.

## Features

- **Start/Stop Control**: Easy-to-use button to start and stop the macro
- **Multiple Keys**: Support for all letters (A-Z), numbers (0-9), function keys (F1-F12), and special keys (Space, Enter, Shift, Ctrl, Alt, Tab, Escape)
- **Individual Timing**: Set custom interval (in milliseconds) for each key
- **Multi-Key Support**: Enable multiple keys simultaneously, each with its own timing
- **Clean UI**: All controls on a single screen for easy access

## Requirements

- .NET 8.0 SDK or later
- Windows OS

## How to Build

Open a terminal in the project directory and run:

```bash
dotnet build
```

## How to Run

```bash
dotnet run
```

## How to Use

1. **Select Keys**: Check the checkbox next to each key you want to press automatically
2. **Set Timing**: Adjust the interval (in milliseconds) for each selected key
   - Default is 1000ms (1 second)
   - Minimum is 10ms
   - Maximum is 999999ms
3. **Start Macro**: Click the "START" button to begin automatic key pressing
4. **Stop Macro**: Click the "STOP" button to stop all key pressing

## Example Usage

- Check "A" with 500ms interval → Presses 'A' every 500ms
- Check "Space" with 2000ms interval → Presses Space every 2 seconds
- Enable multiple keys for complex macros

## Notes

- Each enabled key runs independently with its own timer
- The app will continue running until you click STOP or close the window
- Make sure to click on the target application/window where you want the keys to be pressed before starting the macro

## Safety

- Always use responsibly
- Don't use in applications where automation is prohibited
- The macro will stop automatically when you close the application
