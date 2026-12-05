namespace MemoryLingo.Presentation.Services;

public interface IDialogService
{
	Task ShowErrorAsync(string title, string message);
	Task ShowStopAsync(string title, string message);
	Task<bool> ConfirmAsync(string title, string message);
	Task<string?> PickExcelFileAsync();
	Task<bool> OpenFileAsync(string filePath);
}
