using System.Speech.Synthesis;
using MemoryLingo.Infrastructure.Logging;
using MemoryLingo.Infrastructure.Settings;

namespace MemoryLingo.Infrastructure.SpeechSynthesis;

public interface ISynthesisService
{
	void Dispose();
	void Speak(string lang, string text);
}

public class SynthesisService : IDisposable, ISynthesisService
{
	readonly ILogService _logService;
	readonly ISettingsStore _settingsStore;
	SpeechSynthesizer _synthesizer = new();
	string _currentLang = string.Empty;
	private bool disposedValue;

	public SynthesisService(ILogService logService, ISettingsStore settingsService)
	{
		_logService = logService;
		_settingsStore = settingsService;
	}

	public void Speak(string lang, string text)
	{
		var settings = _settingsStore.Get();
		try
		{
			if (_currentLang != lang)
			{
				if (settings.Speech.TryGetValue(lang, out var langSettings) && langSettings.IsActive)
				{
					_synthesizer.SelectVoice(langSettings.Voice);
					_synthesizer.Rate = langSettings.Rate;
					_synthesizer.SetOutputToDefaultAudioDevice();
					_currentLang = lang;
				}
			}

			if (_currentLang == lang)
			{
				_synthesizer.Speak(text);
			}
		}
		catch (Exception ex)
		{
			_logService.LogError(ex, $"Error during speech synthesis for lang '{lang}' and text '{text}'");
		}
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposedValue)
		{
			if (disposing)
			{
				_synthesizer.Dispose();
			}

			disposedValue = true;
		}
	}

	public void Dispose()
	{
		// Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
