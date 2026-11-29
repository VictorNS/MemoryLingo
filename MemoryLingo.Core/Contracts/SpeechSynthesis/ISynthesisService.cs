namespace MemoryLingo.Infrastructure.SpeechSynthesis;

public interface ISynthesisService
{
	void Dispose();
	void Speak(string lang, string text);
}
