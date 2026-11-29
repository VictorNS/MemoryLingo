namespace MemoryLingo.Core.Contracts.VocabularyProgress;

public interface IVocabularyProgressStore
{
	VocabularyProgressDto Load(string filePath);
	void Save(string filePath, int sessionIndex, VocabularyProgressDto vocabularyProgress);
}
