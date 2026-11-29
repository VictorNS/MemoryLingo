namespace MemoryLingo.Core.Contracts.SpeechSynthesis;

public interface ISynthesisService
{
	void Dispose();
	void Speak(string lang, string text);
}
