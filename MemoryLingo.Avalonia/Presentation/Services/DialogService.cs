using Avalonia.Controls;
using Avalonia.Platform.Storage;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace MemoryLingo.Presentation.Services;

public sealed class DialogService(Window owner) : IDialogService
{
	static readonly FilePickerFileType ExcelFileType = new("Excel files (*.xlsx)")
	{
		Patterns = ["*.xlsx"],
		AppleUniformTypeIdentifiers = ["org.openxmlformats.spreadsheetml.sheet"],
		MimeTypes = ["application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"]
	};

	public Task ShowErrorAsync(string title, string message) =>
		ShowAsync(title, message, ButtonEnum.Ok, Icon.Error);

	public Task ShowStopAsync(string title, string message) =>
		ShowAsync(title, message, ButtonEnum.Ok, Icon.Stop);

	public async Task<bool> ConfirmAsync(string title, string message) =>
		await ShowAsync(title, message, ButtonEnum.YesNo, Icon.Question) == ButtonResult.Yes;

	public async Task<string?> PickExcelFileAsync(string defaultFolder)
	{
		var files = await owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
		{
			SuggestedStartLocation = await owner.StorageProvider.TryGetFolderFromPathAsync(defaultFolder),
			AllowMultiple = false,
			FileTypeFilter = [ExcelFileType]
		});

		return files.Count > 0 ? files[0].TryGetLocalPath() : null;
	}

	public Task<bool> OpenFileAsync(string filePath) =>
		owner.Launcher.LaunchFileInfoAsync(new FileInfo(filePath));

	Task<ButtonResult> ShowAsync(string title, string message, ButtonEnum buttons, Icon icon) =>
		MessageBoxManager
			.GetMessageBoxStandard(title, message, buttons, icon, WindowStartupLocation.CenterOwner)
			.ShowWindowDialogAsync(owner);
}
