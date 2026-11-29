namespace MemoryLingo.Core.Contracts.VocabularyExcel;

public interface IVocabularyExcelReader
{
	VocabularyExcelDto LoadVocabulary(string filePath);
}
