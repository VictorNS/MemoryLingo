namespace MemoryLingo.Infrastructure.VocabularyExcel;

public interface IVocabularyExcelReader
{
	VocabularyExcelDto LoadVocabulary(string filePath);
}
