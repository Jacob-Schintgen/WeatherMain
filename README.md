# WeatherWinForms - C# WinForms port

This is a straightforward port of the original Python Tkinter weather app into a simple C# WinForms application.

## Files
- `Program.cs` - app entry point
- `MainForm.cs` - WinForms UI and event handling (programmatic UI, no designer)
- `WeatherService.cs` - calls Weatherstack API and parses JSON
- `CsvSaver.cs` - saves a simple CSV file
- `button.png` - optional image used in the UI

## Requirements
- .NET 6.0+ SDK (or .NET Framework if you adapt the project)
- Set an environment variable `WEATHERSTACK_KEY` with your Weatherstack API key:
  - Windows (PowerShell): `$env:WEATHERSTACK_KEY = "your_key_here"`
  - Windows (CMD): `setx WEATHERSTACK_KEY "your_key_here"`
  - Or add it in your IDE run configuration.

## Build
Create a new WinForms project in your IDE and replace/Add the .cs files provided, or build with `dotnet`:
```
dotnet new winforms -n WeatherWinForms
# copy the .cs files into the project folder, replace Program.cs if needed
dotnet run
```

## Notes
- The code intentionally reads the API key from an environment variable for security. Do not commit API keys to source control.
- The CSV created is a minimal representation; timezone ID and observation time mapping is limited by the API fields included.
