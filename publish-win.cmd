REM https://learn.microsoft.com/en-us/dotnet/core/deploying/single-file/overview?tabs=cli
dotnet publish .\MemoryLingo.Windows\MemoryLingo.Windows.csproj --verbosity normal --output .\publish\ --runtime win-x64 --self-contained false -p:PublishSingleFile=true
