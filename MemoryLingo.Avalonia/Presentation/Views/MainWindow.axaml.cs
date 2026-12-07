using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using MemoryLingo.Core.Contracts.Logging;
using MemoryLingo.Core.Contracts.Settings;
using MemoryLingo.Core.Contracts.SpeechSynthesis;
using MemoryLingo.Core.Services;
using MemoryLingo.Presentation.Services;
using MemoryLingo.Presentation.ViewModels;

namespace MemoryLingo;

public partial class MainWindow : Window
{
	readonly IWindowSettingsStore? _windowSettingsStore;
	public MainWindowViewModel? ViewModel { get; }

	// required by the Avalonia XAML loader and designer
	public MainWindow()
	{
		InitializeComponent();
	}

	public MainWindow(ISettingsStore settingsService, IPathSettingsStore pathSettingsStore, IWindowSettingsStore windowSettingsStore, EntryValidationService entryValidationService, ILearnService learnService, ILogService logService, ISpeechService speechService, ISynthesisService synthesisService)
		: this()
	{
		_windowSettingsStore = windowSettingsStore;
		var dialogService = new DialogService(this);
		ViewModel = new MainWindowViewModel(settingsService, pathSettingsStore, entryValidationService, learnService, logService, speechService, synthesisService, dialogService);
		RestoreWindowSettings(windowSettingsStore.Get());
	}

	protected override void OnOpened(EventArgs e)
	{
		base.OnOpened(e);

		if (ViewModel is null)
			return;

		ViewModel.Initialize();
		DataContext = ViewModel;
		ViewModel.FocusAnswerRequested += FocusAnswer;
	}

	protected override void OnClosing(WindowClosingEventArgs e)
	{
		base.OnClosing(e);

		if (e.Cancel || _windowSettingsStore is null)
			return;

		// Position is in physical pixels, while the stored settings are in DIPs like in WPF
		var scaling = DesktopScaling;
		_windowSettingsStore.Save(Position.Y / scaling, Position.X / scaling, ClientSize.Height, ClientSize.Width);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		base.OnKeyDown(e);

		if (ViewModel is not null && (e.Key == Key.F1 || e.Key == Key.Escape))
		{
			ViewModel.ShowTipsCommand.Execute(null);
			e.Handled = true;
		}
	}

	void RestoreWindowSettings(WindowSettings windowSettings)
	{
		var scaling = Screens.Primary?.Scaling ?? 1.0;
		WindowStartupLocation = WindowStartupLocation.Manual;
		Position = new PixelPoint((int)Math.Round(windowSettings.Left * scaling), (int)Math.Round(windowSettings.Top * scaling));
		Height = windowSettings.Height;
		Width = windowSettings.Width;
	}

	void FocusAnswer()
	{
		// Background priority runs after the tab switch has been laid out
		Dispatcher.UIThread.Post(() => AnswerTextBox.Focus(), DispatcherPriority.Background);
	}
}
