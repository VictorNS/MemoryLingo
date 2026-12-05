using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MemoryLingo.Core.Contracts.Logging;
using MemoryLingo.Core.Contracts.Settings;
using MemoryLingo.Core.Contracts.SpeechSynthesis;
using MemoryLingo.Core.Contracts.VocabularyExcel;
using MemoryLingo.Core.Contracts.VocabularyProgress;
using MemoryLingo.Core.Contracts.VocabularyReference;
using MemoryLingo.Core.Services;
using MemoryLingo.Infrastructure.Logging;
using MemoryLingo.Infrastructure.Settings;
using MemoryLingo.Infrastructure.VocabularyExcel;
using MemoryLingo.Infrastructure.VocabularyProgress;
using MemoryLingo.Infrastructure.VocabularyReference;
using MemoryLingo.SpeechSynthesis;
using Microsoft.Extensions.DependencyInjection;

namespace MemoryLingo;

public partial class App : Application
{
	ServiceProvider? _serviceProvider;

	public override void Initialize() => AvaloniaXamlLoader.Load(this);

	public override void OnFrameworkInitializationCompleted()
	{
		if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
		{
			var services = new ServiceCollection();

			services.AddSingleton<ILogService, LogService>();
			services.AddSingleton<IPathSettingsStore, PathSettingsStore>();
			services.AddSingleton<ISettingsStore, SettingsStore>();
			services.AddSingleton<IWindowSettingsStore, WindowSettingsStore>();
			services.AddSingleton<IVocabularyReferenceStore, VocabularyReferenceStore>();
			services.AddSingleton<IVocabularyReferenceService, VocabularyReferenceService>();
			services.AddSingleton<IVocabularyProgressStore, VocabularyProgressStore>();
			services.AddSingleton<IVocabularyExcelReader, VocabularyExcelReader>();
			services.AddSingleton<ISynthesisService, SynthesisService>();
			services.AddSingleton<ISpeechService, SpeechService>();
			services.AddSingleton<EntryValidationService>();
			services.AddSingleton<ILearnService, LearnService>();
			services.AddSingleton<MainWindow>();

			_serviceProvider = services.BuildServiceProvider();

			desktop.MainWindow = _serviceProvider.GetRequiredService<MainWindow>();
			desktop.Exit += (_, _) => _serviceProvider.Dispose();
		}

		base.OnFrameworkInitializationCompleted();
	}
}
