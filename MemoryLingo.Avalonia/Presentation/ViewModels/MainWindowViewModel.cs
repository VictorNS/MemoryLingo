using System.Collections.ObjectModel;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MemoryLingo.Core.Contracts.Logging;
using MemoryLingo.Core.Contracts.Settings;
using MemoryLingo.Core.Contracts.SpeechSynthesis;
using MemoryLingo.Core.Contracts.VocabularyReference;
using MemoryLingo.Core.Models;
using MemoryLingo.Core.Services;
using MemoryLingo.Presentation.Commands;
using MemoryLingo.Presentation.Services;

namespace MemoryLingo.Presentation.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
	#region status images
	const string ImagesUri = "avares://MemoryLingo.Avalonia/Presentation/Assets/Images/";
	static readonly Lazy<Bitmap> QuestionMarkImage = new(() => LoadImage("question-mark-16.png"));
	static readonly Lazy<Bitmap> CheckImage = new(() => LoadImage("check-16.png"));
	static readonly Lazy<Bitmap> IncreaseImage = new(() => LoadImage("increase-16.png"));
	static readonly Lazy<Bitmap> DecreaseImage = new(() => LoadImage("decrease-16.png"));

	static Bitmap LoadImage(string fileName) => new(AssetLoader.Open(new Uri(ImagesUri + fileName)));
	#endregion status images

	#region logic properties
	readonly ISettingsStore _settingsService;
	readonly IPathSettingsStore _pathSettingsStore;
	readonly EntryValidationService _entryValidationService;
	readonly ILearnService _learnService;
	readonly ILogService _logService;
	readonly ISpeechService _speechService;
	readonly ISynthesisService _synthesisService;
	readonly IDialogService _dialogService;
	EntryContainer _current = EntryContainer.Empty;
	EntryContainer _previous = EntryContainer.Empty;
	readonly DispatcherTimer _validationTimer = new();
	string _vocabularyLanguage = string.Empty;
	string _vocabularyPath = string.Empty;
	#endregion logic properties

	#region Application settings properties
	readonly int _learnedEntryDelay;

	int _randomizeLevel;
	public int RandomizeLevel
	{
		get => _randomizeLevel;
		set
		{
			if (SetProperty(ref _randomizeLevel, value))
				SaveSettings(settings => settings.Behavior.RandomizeLevel = value);
		}
	}

	int _lessonSize;
	public int LessonSize
	{
		get => _lessonSize;
		set
		{
			if (SetProperty(ref _lessonSize, Math.Clamp(value, 3, 100)))
				SaveSettings(settings => settings.Learn.LessonSize = value);
		}
	}

	int _lessonRepeatCount;
	public int LessonRepeatCount
	{
		get => _lessonRepeatCount;
		set
		{
			if (SetProperty(ref _lessonRepeatCount, Math.Clamp(value, 1, 100)))
				SaveSettings(settings => settings.Learn.LessonRepeatCount = value);
		}
	}
	#endregion Application settings properties

	#region UI properties
	public event Action? FocusAnswerRequested;

	[ObservableProperty] string _ruText = string.Empty;
	[ObservableProperty] string _ruTip = string.Empty;
	[ObservableProperty] string _transcription = string.Empty;
	[ObservableProperty] string _answer = string.Empty;
	[ObservableProperty] string _ruExample = string.Empty;
	[ObservableProperty] string _enExample = string.Empty;
	[ObservableProperty] string _fileName = string.Empty;
	[ObservableProperty] string _prevRuText = string.Empty;
	[ObservableProperty] string _prevRuTip = string.Empty;
	[ObservableProperty] string _prevTranscription = string.Empty;
	[ObservableProperty] string _prevEnText = string.Empty;
	[ObservableProperty] string _prevRuExample = string.Empty;
	[ObservableProperty] string _prevEnExample = string.Empty;
	[ObservableProperty] Bitmap? _prevStatusImage;
	[ObservableProperty] string _prevStatus = string.Empty;
	[ObservableProperty] int _queuesPosition;
	[ObservableProperty] int _queuesTotal;
	[ObservableProperty] int _queuePosition;
	[ObservableProperty] int _queueTotal;
	[ObservableProperty] string _vocabularyStat = string.Empty;
	[ObservableProperty] int _totalEntitiesAnswered;
	[ObservableProperty] ObservableCollection<TokenCheckResult> _tokensResult = [];
	[ObservableProperty] bool _tipsUsedForCurrentEntry;
	[ObservableProperty] bool _hideIncorrectTokens;
	[ObservableProperty] bool _isOverlayVisible;
	[ObservableProperty] int _selectedTabIndex;

	public ObservableCollection<VocabularyReferenceModel> VocabulariesCollection { get; } = [];

	partial void OnAnswerChanged(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
			return;
		RestartValidationTimer();
	}

	static string WrapTranscription(string t) => t.StartsWith('[') ? t : $"[{t}]";
	#endregion UI properties

	public MainWindowViewModel(ISettingsStore settingsService, IPathSettingsStore pathSettingsStore, EntryValidationService entryValidationService, ILearnService learnService,
		ILogService logService, ISpeechService speechService, ISynthesisService synthesisService, IDialogService dialogService)
	{
		_settingsService = settingsService;
		_pathSettingsStore = pathSettingsStore;
		_entryValidationService = entryValidationService;
		_learnService = learnService;
		_logService = logService;
		_speechService = speechService;
		_synthesisService = synthesisService;
		_dialogService = dialogService;

		var settings = settingsService.Get();
		_learnedEntryDelay = settings.Behavior.LearnedEntryDelay;
		_randomizeLevel = settings.Behavior.RandomizeLevel;
		_lessonSize = settings.Learn.LessonSize;
		_lessonRepeatCount = settings.Learn.LessonRepeatCount;

		PrevStatusImage = QuestionMarkImage.Value;

		_validationTimer.Interval = TimeSpan.FromMilliseconds(300);
		_validationTimer.Tick += async (s, e) =>
		{
			_validationTimer.Stop();
			await ProcessAnswer(Answer);
		};
	}

	public void Initialize()
	{
		LoadVocabularyList(true);
		SelectedTabIndex = 0;
	}

	#region commands
	[RelayCommand]
	void ShowTips()
	{
		_validationTimer.Stop();
		TipsUsedForCurrentEntry = true;
		ShowEntry(isInitialize: false);
	}

	void RestartValidationTimer()
	{
		_validationTimer.Stop();
		_validationTimer.Start();
	}

	[RelayCommand]
	void SessionClick(SessionClickParameter? sessionParam)
	{
		if (sessionParam == null)
			return;

		StartVocabularySession(sessionParam.VocabularyFile.FilePath, sessionParam.SessionIndex, true);
	}

	[RelayCommand]
	async Task RefreshSession(SessionClickParameter? sessionParam)
	{
		if (sessionParam == null)
			return;

		var vocabularyFile = sessionParam.VocabularyFile;

		if (!await _dialogService.ConfirmAsync(
			"Confirm Session Restart",
			$"Restart session {sessionParam.SessionIndex + 1} for '{vocabularyFile.FileName}'?"))
			return;

		StartVocabularySession(vocabularyFile.FilePath, sessionParam.SessionIndex, false);
	}

	[RelayCommand]
	async Task OpenCurrentFile()
	{
		if (string.IsNullOrWhiteSpace(_vocabularyPath))
			return;

		try
		{
			if (!await _dialogService.OpenFileAsync(_vocabularyPath))
				await _dialogService.ShowErrorAsync("Error", $"Failed to open file: {_vocabularyPath}");
		}
		catch (Exception ex)
		{
			await _dialogService.ShowErrorAsync("Error", $"Failed to open file: {ex.Message}");
		}
	}
	#endregion commands

	#region VocabularyList
	[RelayCommand]
	void ReloadVocabularies()
	{
		LoadVocabularyList(false);
	}

	void LoadVocabularyList(bool initialLoad)
	{
		var vocabularies = _learnService.LoadVocabularyList(forceReloadSession: !initialLoad);
		ReplaceVocabularies(vocabularies);
	}

	[RelayCommand]
	async Task AddVocabulary()
	{
		var pathSettings = _pathSettingsStore.Get();
		var filePath = await _dialogService.PickExcelFileAsync(pathSettings.VocabularyListPath);
		if (string.IsNullOrWhiteSpace(filePath))
			return;
		var path = Path.GetDirectoryName(filePath);
		if (!pathSettings.VocabularyListPath.Equals(path, StringComparison.OrdinalIgnoreCase))
			return;
		var fileName = Path.GetFileName(filePath);
		if (VocabulariesCollection.Any(v => v.FileName.Equals(fileName, StringComparison.OrdinalIgnoreCase)))
		{
			await _dialogService.ShowStopAsync("Duplicate", "This vocabulary file is already added.");
			return;
		}

		var vocabularyFile = _learnService.AddVocabularyFile(filePath);
		ReplaceVocabularies([.. VocabulariesCollection, vocabularyFile]);
	}

	[RelayCommand]
	void DeleteVocabulary(VocabularyReferenceModel? vocabularyFile)
	{
		if (vocabularyFile == null)
			return;

		_learnService.RemoveVocabularyFile(vocabularyFile.FileName);
		VocabulariesCollection.Remove(vocabularyFile);
	}

	// TableView has no built-in sorting, so the collection itself is kept sorted by the last session time
	void ReplaceVocabularies(IEnumerable<VocabularyReferenceModel> vocabularies)
	{
		var sorted = vocabularies.OrderByDescending(v => v.LastSessionLocalTime).ToList();

		VocabulariesCollection.Clear();
		foreach (var vocab in sorted)
			VocabulariesCollection.Add(vocab);
	}
	#endregion VocabularyList

	#region Lesson
	[RelayCommand]
	void ReloadLesson()
	{
		if (string.IsNullOrWhiteSpace(_vocabularyPath) || !_current.IsReady)
			return;

		StartVocabularySession(_vocabularyPath, _current.Session.SessionIndex, true);
	}
	#endregion Lesson

	#region Application settings
	void SaveSettings(Action<SettingsDto> updateSettings)
	{
		try
		{
			var settings = _settingsService.Get();
			updateSettings(settings);
			_settingsService.Save(settings);
		}
		catch (Exception ex)
		{
			_ = _dialogService.ShowErrorAsync("Error", "An error occurred while saving the settings.");
			_logService.LogError(ex, nameof(SaveSettings));
			SelectedTabIndex = 0;
		}
	}
	#endregion Application settings

	#region Show/Hide UI elements
	void ShowSessionInfo(EntryCurrentSession sessionProgress)
	{
		QueuePosition = sessionProgress.QueueCount == 0 ? 0 : sessionProgress.QueueIndex + 1;
		QueueTotal = sessionProgress.QueueCount;
		VocabularyStat = $"{sessionProgress.VocabularyLearnedCount}/{sessionProgress.VocabularyEntriesCount}";
	}

	void ShowEntry(bool isInitialize)
	{
		HideIncorrectTokens = false;
		RuText = _current.Entry.RuText;
		RuTip = _current.Entry.RuTip;

		if (isInitialize)
		{
			Answer = string.Empty;
			TipsUsedForCurrentEntry = false;
		}

		if (TipsUsedForCurrentEntry)
		{
			Transcription = WrapTranscription(_current.Entry.Transcription);
			RuExample = _current.Entry.RuExample;
			EnExample = _current.Entry.EnExample;

			var tokens = EntryValidationService.SplitIntoTokens(_current.Entry.EnText);
			TokensResult = [.. tokens.Select(x => x with { IsMatch = true })];
		}
		else
		{
			Transcription = string.Empty;
			RuExample = string.Empty;
			EnExample = string.Empty;
			TokensResult = [];
		}

		QueuesPosition = _current.Session.TotalEntriesCompletedCount + 1;
	}

	void HideEntry()
	{
		HideIncorrectTokens = false;
		RuText = string.Empty;
		RuTip = string.Empty;
		Answer = string.Empty;
		Transcription = string.Empty;
		RuExample = string.Empty;
		EnExample = string.Empty;
		TokensResult = [];
	}

	void ShowPreviousEntry()
	{
		PrevRuText = _previous.Entry.RuText;
		PrevRuTip = _previous.Entry.RuTip;
		PrevEnText = _previous.Entry.EnText;
		PrevTranscription = WrapTranscription(_previous.Entry.Transcription);
		PrevRuExample = _previous.Entry.RuExample;
		PrevEnExample = _previous.Entry.EnExample;
		PrevStatusImage = (_previous.Progress.CorrectAnswers == 0 && _previous.Progress.TotalAttempts == 0
			? QuestionMarkImage
			: _previous.Progress.IsLearned
				? CheckImage
				: _previous.Progress.IsLastAttemptSuccess
					? IncreaseImage
					: DecreaseImage).Value;
		PrevStatus = $"{_previous.Progress.CorrectAnswers}/{_previous.Progress.TotalAttempts}";
	}
	#endregion Show/Hide UI elements

	void StartVocabularySession(string filePath, int sessionIndex, bool continueSession)
	{
		try
		{
			var vocabulary = _learnService.StartVocabularySession(filePath, sessionIndex, continueSession);
			if (vocabulary is null)
				return;

			IsOverlayVisible = false;
			_vocabularyLanguage = vocabulary.Lang;
			_vocabularyPath = vocabulary.FilePath;
			FileName = vocabulary.FileName;
			ShowPreviousEntry();
			_current = _learnService.GetFirstEntry();
			ShowEntry(isInitialize: true);
			ShowSessionInfo(_current.Session);
			SelectedTabIndex = 1;
			TotalEntitiesAnswered = 0;
			QueuesPosition = 1;
			QueuesTotal = LessonSize * LessonRepeatCount;
			FocusAnswerRequested?.Invoke();
		}
		catch (Exception ex)
		{
			_ = _dialogService.ShowErrorAsync("Error", $"Failed to start session: {ex.Message}");
			_logService.LogError(ex, nameof(StartVocabularySession));
		}
	}

	async Task ProcessAnswer(string answer)
	{
		ShowEntry(isInitialize: false);
		var wordResults = _entryValidationService.GetEntryCheckResult(answer, _current.Entry.EnText);

		if (wordResults.IsCorrect)
		{
			IsOverlayVisible = true;
			// let the overlay render before the synchronous work below
			await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);

			try
			{
				// the answer is considered correct if no tips were used
				bool isAnswerCorrect = !TipsUsedForCurrentEntry;

				_previous = _learnService.SaveEntryProgress(_current.Entry.RuText, isAnswerCorrect);
				HideEntry();
				ShowPreviousEntry();
				TotalEntitiesAnswered++;

				if (isAnswerCorrect)
				{
					ShowSessionInfo(_previous.Session);
					ReplaceVocabularies(_learnService.GetVocabularyList());
				}
			}
			catch (Exception ex)
			{
				_logService.LogError(ex, nameof(ProcessAnswer));
				SelectedTabIndex = 0;
				await _dialogService.ShowErrorAsync("Error", "An error occurred while processing the answer.");
				return;
			}

			await SpeakPreviousEntryThenInitializeNext();
			return;
		}

		if (wordResults.IsSimilar)
		{
			HideIncorrectTokens = true;
			TokensResult = [.. wordResults.Tokens];
		}
	}

	async Task SpeakPreviousEntryThenInitializeNext()
	{
		await Task.Delay(TimeSpan.FromMilliseconds(100));
		await SpeakPreviousEntry();
		await Task.Delay(TimeSpan.FromMilliseconds(100));

		InitializeNextEntry();

		while (_current.Progress.IsLearned || _current.Progress.IsLastAttemptSuccess)
		{
			IsOverlayVisible = true;
			_previous = _current;
			ShowPreviousEntry();
			await Task.Delay(TimeSpan.FromMilliseconds(_learnedEntryDelay));
			await SpeakPreviousEntry();
			await Task.Delay(TimeSpan.FromMilliseconds(100));
			InitializeNextEntry();
		}
	}

	async Task SpeakPreviousEntry()
	{
		if (string.IsNullOrWhiteSpace(_vocabularyLanguage))
			return;

		var (text, example) = _speechService.PrepareTextAndExample(_previous.Entry.EnText, _previous.Entry.EnExample);

		if (!string.IsNullOrEmpty(text))
		{
			_synthesisService.Speak(_vocabularyLanguage, text);
		}

		if (!string.IsNullOrEmpty(example))
		{
			await Task.Delay(TimeSpan.FromMilliseconds(300));
			_synthesisService.Speak(_vocabularyLanguage, example);
		}
	}

	void InitializeNextEntry()
	{
		try
		{
			var newEntryContainer = _learnService.GetNextEntry();

			if (!newEntryContainer.IsReady)
			{
				_current = EntryContainer.Empty;
				LoadVocabularyList(false);
				SelectedTabIndex = 0;
				return;
			}

			_current = newEntryContainer;

			if (newEntryContainer.Session.QueueIndex == 0)
			{
				LoadVocabularyList(false);
			}

			ShowEntry(isInitialize: true);
			ShowSessionInfo(_current.Session);

			IsOverlayVisible = false;
		}
		catch (Exception ex)
		{
			_ = _dialogService.ShowErrorAsync("Error", "An error occurred while initializing the next entry.");
			_logService.LogError(ex, nameof(InitializeNextEntry));
			SelectedTabIndex = 0;
		}
	}
}
