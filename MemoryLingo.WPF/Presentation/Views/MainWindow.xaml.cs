using System.Windows;
using MemoryLingo.Core.Contracts.Logging;
using MemoryLingo.Core.Contracts.Settings;
using MemoryLingo.Core.Contracts.SpeechSynthesis;
using MemoryLingo.Core.Services;
using MemoryLingo.Presentation.ViewModels;
using SWI = System.Windows.Input;

namespace MemoryLingo;

public partial class MainWindow : Window
{
	readonly IWindowSettingsStore _windowSettingsStore;
	public MainWindowViewModel ViewModel { get; }

	public MainWindow(ISettingsStore settingsService, IPathSettingsStore pathSettingsStore, IWindowSettingsStore windowSettingsStore, EntryValidationService entryValidationService, ILearnService learnService, ILogService logService, ISpeechService speechService, ISynthesisService synthesisService)
	{
		InitializeComponent();
		_windowSettingsStore = windowSettingsStore;
		ViewModel = new MainWindowViewModel(settingsService, pathSettingsStore, entryValidationService, learnService, logService, speechService, synthesisService);
	}

	void Window_Loaded(object sender, RoutedEventArgs e)
	{
		var windowSettings = _windowSettingsStore.Get();
		Top = windowSettings.Top;
		Left = windowSettings.Left;
		Height = windowSettings.Height;
		Width = windowSettings.Width;

		ViewModel.Initialize();
		DataContext = ViewModel;

		ViewModel.FocusAnswerRequested += FocusAnswer;

		// Add KeyDown event handler for F1 key
		KeyDown += MainWindow_KeyDown;
	}

	void FocusAnswer()
	{
		Dispatcher.BeginInvoke(() =>
		{
			AnswerTextBox.Focus();
			SWI.Keyboard.Focus(AnswerTextBox);
		}, System.Windows.Threading.DispatcherPriority.Input);
	}

	void Window_Closed(object sender, EventArgs e)
	{
		_windowSettingsStore.Save(Top, Left, Height, Width);
	}

	void MainWindow_KeyDown(object sender, SWI.KeyEventArgs e)
	{
		if (e.Key == SWI.Key.F1 || e.Key == SWI.Key.Escape)
		{
			ViewModel.ShowTipsCommand.Execute(null);
			e.Handled = true;
		}
	}
}
