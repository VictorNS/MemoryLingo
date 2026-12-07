namespace MemoryLingo.Core.Contracts.VocabularyReference;

public interface IVocabularyReferenceStore
{
	IReadOnlyList<VocabularyReferenceDto> Load();
	IReadOnlyList<VocabularyReferenceDto> GetVocabularyList();
	void Save(IReadOnlyList<VocabularyReferenceDto> vocabularies);
	void AddAndSave(VocabularyReferenceDto file);
	void RemoveAndSave(string fileName);
	void UpdateSessionAndSave(string fileName, int sessionIndex, int learnedEntries, int totalEntries);
}
