# MemoryLingo
Learn and remember real-world phrases faster with spaced repetition.

## Projects

- `MemoryLingo.Core`: platform-independent learning logic, models and service contracts.
- `MemoryLingo.Infrastructure`: shared file storage, Excel reading and logging.
- `MemoryLingo.Windows`: the Windows WPF application and Windows speech synthesis.
- `MemoryLingo.Tests`: tests for the shared logic.

Open `MemoryLingo.slnx` in Visual Studio and run `MemoryLingo.Windows`, or use `dotnet run --project MemoryLingo.Windows\MemoryLingo.Windows.csproj` on Windows. Run the tests with `dotnet test MemoryLingo.Tests\MemoryLingo.Tests.csproj`. The projects target .NET 10; the Windows application requires the Windows Desktop runtime.

The future Avalonia application is not included yet. Some shared contracts retain their existing `MemoryLingo.Infrastructure` namespaces for compatibility; the project dependencies run from Windows to Infrastructure to Core.
