# MemoryLingo
Learn and remember real-world phrases faster with spaced repetition.

## Projects

- `MemoryLingo.Core`: platform-independent learning logic, models and service contracts.
- `MemoryLingo.Infrastructure`: shared file storage, Excel reading and logging.
- `MemoryLingo.Windows`: the Windows WPF application and Windows speech synthesis.
- `MemoryLingo.Avalonia`: an initial cross-platform Avalonia desktop application.
- `MemoryLingo.Tests`: tests for the shared logic.

Open `MemoryLingo.slnx` in your IDE and run the desired application, or use `dotnet run --project MemoryLingo.Windows\MemoryLingo.Windows.csproj` on Windows or `dotnet run --project MemoryLingo.Avalonia\MemoryLingo.Avalonia.csproj` for Avalonia. VS Code includes launch configurations for both applications. Run the tests with `dotnet test MemoryLingo.Tests\MemoryLingo.Tests.csproj`. The projects target .NET 10; the Windows application requires the Windows Desktop runtime.

On macOS, build the Avalonia project directly rather than the whole solution, which also contains the Windows-only WPF project. Some shared contracts retain their existing `MemoryLingo.Infrastructure` namespaces for compatibility; both applications reference Infrastructure and Core.

## Settings

"windowSettings.json" is stored in `DefaultFilesOptions.AppFolder`, it's
- `/Users/<username>/Library/Application Support/MemoryLingo` for MacOS
- `C:\Users\<username>\AppData\Local\MemoryLingo` for Windows
