using System.Text.Json;
using MemoryLingo.Core.Contracts.Settings;
using MemoryLingo.Core.Contracts.VocabularyReference;

namespace MemoryLingo.Infrastructure.VocabularyReference;

public class VocabularyReferenceStore : IVocabularyReferenceStore
{
	readonly string _filePath;
	List<VocabularyReferenceDto> _vocabularies = [];

	public VocabularyReferenceStore(IPathSettingsStore pathSettingsStore)
	{
		var settings = pathSettingsStore.Get();
		_filePath = Path.Combine(settings.VocabularyListPath, "vocabulary-list.json");
	}

	public IReadOnlyList<VocabularyReferenceDto> Load()
	{
		if (File.Exists(_filePath))
		{
			_vocabularies = JsonSerializer.Deserialize<List<VocabularyReferenceDto>>(File.ReadAllText(_filePath), DefaultFilesOptions.SerializerOptions)
				?? [];
		}

		foreach (var vocabularyFile in _vocabularies)
		{
			vocabularyFile.EnsureValid();
		}

		return _vocabularies;
	}

	public IReadOnlyList<VocabularyReferenceDto> GetVocabularyList()
	{
		return _vocabularies;
	}

	public void AddAndSave(VocabularyReferenceDto file)
	{
		_vocabularies.Add(file);
		Save();
	}

	public void RemoveAndSave(string fileName)
	{
		var vocabulary = _vocabularies.FirstOrDefault(x => x.FileName.Equals(fileName, StringComparison.OrdinalIgnoreCase));

		if (vocabulary is null)
			return;

		_vocabularies.Remove(vocabulary);
		Save();
	}

	public void UpdateSessionAndSave(string fileName, int sessionIndex, int learnedEntries, int totalEntries)
	{
		var vocabulary = _vocabularies.FirstOrDefault(x => x.FileName.Equals(fileName, StringComparison.OrdinalIgnoreCase));

		if (vocabulary is null)
			return;

		vocabulary.EnsureValid();
		var session = vocabulary.Sessions[sessionIndex];
		session.LastUpdated = DateTime.UtcNow;
		session.LearnedEntries = learnedEntries;
		session.TotalEntries = totalEntries;

		Save();
	}

	public void Save(IReadOnlyList<VocabularyReferenceDto> vocabularies)
	{
		_vocabularies = vocabularies.ToList();
		Save();
	}

	public void Save()
	{
		var json = JsonSerializer.Serialize(_vocabularies, DefaultFilesOptions.SerializerOptions);
		File.WriteAllText(_filePath, json);
	}
}
