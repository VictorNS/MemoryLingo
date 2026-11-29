namespace MemoryLingo.Infrastructure.Settings;

public interface ISettingsStore
{
	SettingsDto Get();
	void Save(SettingsDto settings);
}
