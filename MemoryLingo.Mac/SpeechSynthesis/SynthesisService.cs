using System.Diagnostics;
using MemoryLingo.Core.Contracts.Logging;
using MemoryLingo.Core.Contracts.Settings;
using MemoryLingo.Core.Contracts.SpeechSynthesis;

namespace MemoryLingo.SpeechSynthesis;

public class SynthesisService : IDisposable, ISynthesisService
{
	readonly ILogService _logService;
	readonly ISettingsStore _settingsStore;

	public SynthesisService(ILogService logService, ISettingsStore settingsStore)
	{
		_logService = logService;
		_settingsStore = settingsStore;
	}

	public void Speak(string lang, string text)
	{
		var settings = _settingsStore.Get();
		try
		{
			if (lang == "bg")
			{
				var voice = "Daria";
				if (settings.Speech.TryGetValue(lang, out var langSettings) && langSettings.IsActive)
				{
					voice = langSettings.Voice;
				}

				var psi = new ProcessStartInfo("say");
				psi.ArgumentList.Add("-v");
				psi.ArgumentList.Add(voice);
				psi.ArgumentList.Add(string.Empty);

				psi.ArgumentList[2] = text;

				using (var process = Process.Start(psi))
				{
					if (process == null)
					{
						_logService.LogError(new Exception("Failed to start the process."), $"Error during speech synthesis for lang '{lang}' and text '{text}'");
						return;
					}

					process.WaitForExit();
					if (process.ExitCode != 0)
					{
						_logService.LogError(new Exception("Process exited with non-zero exit code"), $"Error during speech synthesis for lang '{lang}' and text '{text}'");
					}
				}
			}
		}
		catch (Exception ex)
		{
			_logService.LogError(ex, $"Error during speech synthesis for lang '{lang}' and text '{text}'");
		}
	}

	public void Dispose()
	{
	}
}
