namespace MemoryLingo.Infrastructure.Logging;

public interface ILogService
{
	void LogError(Exception ex, string context);
}
