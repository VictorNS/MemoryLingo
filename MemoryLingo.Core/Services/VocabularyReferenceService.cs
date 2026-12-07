using MemoryLingo.Core.Contracts.Settings;
using MemoryLingo.Core.Contracts.VocabularyReference;

namespace MemoryLingo.Core.Services;

public interface IVocabularyReferenceService
{
	IReadOnlyList<VocabularyReferenceModel> Load();
	IReadOnlyList<VocabularyReferenceModel> GetVocabularyList();
	void AddAndSave(VocabularyReferenceModel file);
	void RemoveAndSave(string fileName);
	void Save(IReadOnlyList<VocabularyReferenceModel> vocabularies);
	void UpdateSessionAndSave(string fileName, int sessionIndex, int learnedEntries, int totalEntries);
}

public class VocabularyReferenceService : IVocabularyReferenceService
{
	readonly IVocabularyReferenceStore _vocabularyReferenceStore;
	readonly IPathSettingsStore _pathSettingsStore;

	public VocabularyReferenceService(IVocabularyReferenceStore vocabularyReferenceStore, IPathSettingsStore pathSettingsStore)
	{
		_vocabularyReferenceStore = vocabularyReferenceStore;
		_pathSettingsStore = pathSettingsStore;
	}

	public IReadOnlyList<VocabularyReferenceModel> Load()
	{
		return MapDtoListToVocabularyList(_vocabularyReferenceStore.Load());
	}

	public IReadOnlyList<VocabularyReferenceModel> GetVocabularyList()
	{
		return MapDtoListToVocabularyList(_vocabularyReferenceStore.GetVocabularyList());
	}

	public void Save(IReadOnlyList<VocabularyReferenceModel> vocabularies)
	{
		_vocabularyReferenceStore.Save(MapVocabularyListDtoList(vocabularies));
	}

	public void AddAndSave(VocabularyReferenceModel vocabulary)
	{
		_vocabularyReferenceStore.AddAndSave(MapVocabularyToDto(vocabulary));
	}

	public void RemoveAndSave(string fileName)
	{
		_vocabularyReferenceStore.RemoveAndSave(fileName);
	}

	public void UpdateSessionAndSave(string fileName, int sessionIndex, int learnedEntries, int totalEntries)
	{
		_vocabularyReferenceStore.UpdateSessionAndSave(fileName, sessionIndex, learnedEntries, totalEntries);
	}

	private List<VocabularyReferenceModel> MapDtoListToVocabularyList(IReadOnlyList<VocabularyReferenceDto> dataList)
	{
		var settings = _pathSettingsStore.Get();

		return dataList.Select(data =>
		{
			data.EnsureValid();

			var fileName = data.FileName;
			var filePath = Path.Combine(settings.VocabularyListPath, fileName);

			return new VocabularyReferenceModel
			{
				FilePath = filePath,
				FileName = fileName,
				Sessions = data.Sessions,
				ErrorMessage = data.ErrorMessage
			};
		}).ToList();
	}

	private IReadOnlyList<VocabularyReferenceDto> MapVocabularyListDtoList(IReadOnlyList<VocabularyReferenceModel> models)
	{
		return models.Select(MapVocabularyToDto).ToList();
	}

	private VocabularyReferenceDto MapVocabularyToDto(VocabularyReferenceModel vocabulary)
	{
		return new VocabularyReferenceDto
		{
			FileName = vocabulary.FileName,
			Sessions = vocabulary.Sessions,
			ErrorMessage = vocabulary.ErrorMessage
		};
	}
}
