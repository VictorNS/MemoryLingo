namespace MemoryLingo.Core.Contracts.VocabularyReference;

public interface IVocabularyReferenceStore
{
	IReadOnlyList<VocabularyReferenceDto> Load();
	IReadOnlyList<VocabularyReferenceDto> GetVocabularyList();
	void Save(IReadOnlyList<VocabularyReferenceDto> vocabularies);
	void AddAndSave(VocabularyReferenceDto file);
	void RemoveAndSave(string filePath);
	void UpdateSessionAndSave(string filePath, int sessionIndex, int learnedEntries, int totalEntries);
}
