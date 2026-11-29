namespace MemoryLingo.Core.Contracts.Logging;

public interface ILogService
{
	void LogError(Exception ex, string context);
}
