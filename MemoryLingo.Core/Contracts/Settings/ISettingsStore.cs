namespace MemoryLingo.Core.Contracts.Settings;

public interface ISettingsStore
{
	SettingsDto Get();
	void Save(SettingsDto settings);
}
