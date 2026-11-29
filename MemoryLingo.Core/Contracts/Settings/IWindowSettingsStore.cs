namespace MemoryLingo.Core.Contracts.Settings;

public interface IWindowSettingsStore
{
	WindowSettings Get();
	void Save(double top, double left, double height, double width);
}
