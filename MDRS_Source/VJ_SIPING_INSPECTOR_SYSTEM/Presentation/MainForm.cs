using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using DevExpress.XtraEditors;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;
using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

public sealed partial class MainForm : XtraForm
{
    private const string NotAvailableValue = "NA";
    private const int ProgressTotal = 4;
    private static readonly Color Navy = Color.FromArgb(24, 34, 57);
    private static readonly Color Blue = Color.FromArgb(44, 107, 237);
    private static readonly Color Green = Color.FromArgb(24, 170, 107);
    private static readonly Color Amber = Color.FromArgb(241, 160, 45);
    private static readonly Color Red = Color.FromArgb(224, 67, 67);
    private readonly AppSettings _settings = null!;
    private readonly JsonSettingsStore _settingsStore = null!;
    private readonly CsvLogService _logger = null!;
    private readonly ShiftProductionStore? _production;
    private readonly Func<InspectionResult, CancellationToken, Task> _saveDefect = null!;
    private readonly Func<CancellationToken, Task> _checkMes = null!;
    private readonly CancellationTokenSource _lifetime = new();
    private readonly Dictionary<string, TouchButton> _modelButtons = [];
    private readonly Dictionary<string, TouchButton> _sizeButtons = [];
    private readonly Dictionary<string, TouchButton> _sideButtons = [];
    private readonly Dictionary<int, TouchButton> _issueButtons = [];
    private readonly Dictionary<string, ChoiceGroupVisual> _choiceGroupVisuals = [];
    private readonly HashSet<int> _selectedIssueCodes = [];
    private IReadOnlyList<IssueTypeDefinition> _issueTypes = [];
    private IssuePanelVisual? _issuePanelVisual;
    private string? _issueButtonModel;
    private string? _selectedModel;
    private string? _selectedSize;
    private string? _selectedSide;
    private UiLocalization.Context _uiLanguage = null!;
    private ProductionDashboardForm? _productionDashboard;
    private int _productionDashboardLoads;
    private bool _productionCountRefreshing;
    private bool _productionCountUnavailable;
    private bool _healthCheckRunning;
    private bool _saveInProgress;
    private bool _settingsDialogOpen;
    private bool _languageChangeInProgress;
    private bool _modelChangeInProgress;
    private bool _closing;
    private bool _shutdownComplete;
    private bool _fittingSummaryTitles;
    private bool _summaryTitleFitPending;

    public MainForm()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        InitializeComponent();
        ApplyApplicationVersion();
        UiTextLayout.Attach(_cancelButton, minimumFontScale: 0.5F);
        UiTextLayout.Attach(_saveButton, minimumFontScale: 0.5F);
        UiLocalization.Attach(this);
    }

    public MainForm(AppSettings settings, JsonSettingsStore settingsStore, CsvLogService logger,
        ShiftProductionStore production, Func<InspectionResult, CancellationToken, Task> saveDefect,
        Func<CancellationToken, Task> checkMes) : this()
    {
        _settings = settings;
        _settingsStore = settingsStore;
        _logger = logger;
        _production = production;
        _saveDefect = saveDefect;
        _checkMes = checkMes;
        var catalog = UiTextCatalog.Load(settingsStore.Root);
        _uiLanguage = new(catalog, settings.Language);
        UiLocalization.SetContext(this, _uiLanguage);
        foreach (var notice in catalog.Notices)
            _ = LogSettingsChangeAsync("Warning", "UiTextConfigurationNotice", notice);

        InitializeRuntimeControls();
        ResetInspection();
    }

    private bool ProductInputAvailable =>
        !_saveInProgress && !_modelChangeInProgress && !_languageChangeInProgress && !_closing;

    private bool CanShowClickOnceUpdate =>
        ProductInputAvailable && !_settingsDialogOpen && _productionDashboard is null;

    private void InitializeRuntimeControls()
    {
        _choiceGroupVisuals["MODEL"] = new(_modelBorder, _modelGroup, null, _modelTitle, _modelStatus, _modelChoices);
        _choiceGroupVisuals["SIZE"] = new(_sizeBorder, _sizeGroup, _sizeHeading, _sizeTitle, _sizeStatus, _sizeChoices);
        _choiceGroupVisuals["SIDE"] = new(_sideBorder, _sideGroup, null, _sideTitle, _sideStatus, _sideChoices);
        _issuePanelVisual = new(_issueBorder, _issueOuter, _issueHeading, _issueTitle, _issuesFlow);
        PopulateInspectionOptionButtons();

        _settingsButton.Click += async (_, _) => await OpenSettingsAsync();
        _cancelButton.Click += async (_, _) =>
        {
            var log = LogButtonTouchAsync("ACTION", "CANCEL");
            ResetInspection();
            await log;
        };
        _saveButton.Click += async (_, _) =>
        {
            var log = LogButtonTouchAsync("ACTION", "SAVE");
            await SaveInspectionAsync();
            await log;
        };
        _englishButton.Click += async (_, _) => await ChangeLanguageAsync("en");
        _vietnameseButton.Click += async (_, _) => await ChangeLanguageAsync("vi");
        _clockTimer.Tick += (_, _) => UpdateClock();
        _healthTimer.Tick += async (_, _) => await UpdateHealthAsync();
        Shown += async (_, _) =>
        {
            ScheduleSummaryTitleFit();
            _clockTimer.Start();
            _healthTimer.Start();
            UpdateClock();
            await UpdateHealthAsync();
        };
        FormClosing += HandleFormClosing;
        Disposed += (_, _) => _lifetime.Dispose();
        Resize += (_, _) => PositionCompletionBanner();
        _issuesFlow.Resize += (_, _) => LayoutIssueButtons();
        _summaryLayout.SizeChanged += (_, _) => ScheduleSummaryTitleFit();
        _rootLayout.SizeChanged += (_, _) => ScheduleSummaryTitleFit();
        _productLayout.SizeChanged += (_, _) => ScheduleSummaryTitleFit();
        foreach (var target in new[] { _totalCountTitle, _totalCountValue })
        {
            target.Cursor = Cursors.Hand;
            target.Click += (_, _) => OpenProductionDashboard();
        }
        foreach (var label in new[] { _clockLabel, _titleLabel, _processValue, _feedback })
            UiTextLayout.Attach(label);
        foreach (var label in new[] { _totalCountValue, _workstationValue, _lineFixedValue, _machineFixedValue,
                     _lastIdValue, _seasonValue, _colorCodeValue, _progressValue })
            UiTextLayout.Attach(label, singleLine: true);
        foreach (var label in new[] { _titleLabel, _clockLabel, _totalCountTitle, _totalCountValue, _processTitle,
                     _lastIdTitle, _workstationTitle, _seasonTitle, _lineGroupTitle, _colorCodeTitle,
                     _machineGroupTitle, _progressTitle, _modelTitle, _sideTitle, _issueTitle, _issueCount, _issueStepStatus })
            label.TextChanged += (_, _) => ScheduleSummaryTitleFit();
        PositionCompletionBanner();
    }

    private async Task OpenSettingsAsync()
    {
        if (_settingsDialogOpen || !ProductInputAvailable) return;
        _settingsDialogOpen = true;
        var logs = new List<Task> { LogButtonTouchAsync("SYSTEM", "SETTING") };
        try
        {
            if (!SettingsAccess.Request(this, _settings.SettingsPassword,
                result => logs.Add(LogButtonTouchAsync("SETTING", result)))) return;

            using var dialog = new SettingsForm(_settings, button => LogButtonTouchAsync("SETTING", button),
                inspectionOptionsSaved: ApplyInspectionOptions,
                applyBasicInformation: values => ApplyBasicInformationAsync(values.ProcessName, values.LineNumber,
                    values.MachineNumber, values.WorkstationId),
                applyShiftSchedule: ApplyShiftScheduleAsync,
                applyMes: ApplyMesSettingsAsync);
            dialog.ShowDialog(this);
        }
        finally
        {
            _settingsDialogOpen = false;
            await Task.WhenAll(logs);
            if (!_closing && !IsDisposed) UpdateUiState();
        }
    }

    private async Task<SettingsApplyResult> ApplyMesSettingsAsync(MesSettings mes)
    {
        var snapshot = CreateSettingsSnapshot();
        snapshot.Mes = mes;
        var failure = await SaveSettingsSnapshotAsync(snapshot, "DB Server", "MesSettingsChangeFailed");
        if (failure is not null) return failure;
        _settings.Mes = mes;
        SetStatus(_mesStatus, "DB Server", Amber);
        await UpdateHealthAsync();
        await LogSettingsChangeAsync("Info", "MesSettingsChanged", "DB Server connection settings were applied.");
        return new(true, "DB Server settings saved and applied.");
    }

    private async Task ChangeLanguageAsync(string language)
    {
        if (!ProductInputAvailable || _settingsDialogOpen || _uiLanguage.Language == language) return;
        _languageChangeInProgress = true;
        UpdateUiState();
        try
        {
            var snapshot = CreateSettingsSnapshot();
            snapshot.Language = language;
            if (await SaveSettingsSnapshotAsync(snapshot, "LANGUAGE", "LanguageChangeFailed") is not null) return;

            var catalog = UiTextCatalog.Load(_settingsStore.Root);
            _settings.Language = language;
            _uiLanguage.Language = language;
            _uiLanguage.Catalog = catalog;
            UiLocalization.Refresh(this);
            await LogButtonTouchAsync("LANGUAGE", language.ToUpperInvariant());
            await LogSettingsChangeAsync("Info", "LanguageChanged", $"Language={language}; File={catalog.FilePath}");
            foreach (var notice in catalog.Notices)
                await LogSettingsChangeAsync("Warning", "UiTextConfigurationNotice", notice);
        }
        finally
        {
            _languageChangeInProgress = false;
            if (!_closing && !IsDisposed) UpdateUiState();
        }
    }

    private void PopulateInspectionOptionButtons()
    {
        PopulateChoiceButtons(ResolveConfiguredValues(_settings.Models, "FREE3.0"), _modelButtons, _modelChoices,
            OnModelSelected, "MODEL", useBalancedGrid: false);
        PopulateChoiceButtons(ResolveConfiguredValues(_settings.ShoeSizes, "3T"), _sizeButtons, _sizeChoices,
            OnSizeSelected, "SIZE", useBalancedGrid: true);
        PopulateChoiceButtons(ResolveConfiguredValues(_settings.Sides, "L"), _sideButtons, _sideChoices,
            OnSideSelected, "SIDE", useBalancedGrid: false);
    }

    private void ApplyInspectionOptions(InspectionOptions options)
    {
        options.Validate();
        _settings.InspectionOptions = options;
        PopulateInspectionOptionButtons();
        _selectedModel = _settings.FindModelMapping(_settings.ManualProductionModel)?.Display.Trim();
        _selectedSize = _selectedModel is not null && _selectedSize is not null && _sizeButtons.ContainsKey(_selectedSize)
            ? _selectedSize : null;
        _selectedSide = _selectedSize is not null && _selectedSide is not null && _sideButtons.ContainsKey(_selectedSide)
            ? _selectedSide : null;
        RefreshModelIssues();
        _selectedIssueCodes.RemoveWhere(code => !_issueButtons.ContainsKey(code));
        if (!IsInformationReady()) _selectedIssueCodes.Clear();
        UpdateUiState();
        SetFeedback("INSPECTION OPTIONS SAVED AND APPLIED", Blue);
    }


    private void ApplyApplicationVersion()
    {
        // Direct launches use the MDRS assembly version without its Git build suffix.
        var assembly = typeof(MainForm).Assembly;
        var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion.Split('+')[0] ?? assembly.GetName().Version?.ToString(3) ?? "0.0.0";
        if (ClickOnceStartupRegistration.IsDeployed &&
            Version.TryParse(Environment.GetEnvironmentVariable("ClickOnce_CurrentVersion"), out var deploymentVersion))
            version = deploymentVersion.ToString();
        if (Version.TryParse(version, out var displayVersion)) version = FormatDisplayVersion(displayVersion);
        // Show the version only in the window caption; keep the Designer header unchanged.
        Text = $"MDRS - Machine Defect Reporting System v{version}";
    }

    private static string FormatDisplayVersion(Version version) => version is { Build: 0, Revision: >= 0 }
        ? $"{version.Major}.{version.Minor}.{version.Revision}" : version.ToString();


    private static IReadOnlyList<string> ResolveConfiguredValues(IEnumerable<string>? values, string fallback)
    {
        var configured = values?
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray() ?? [];
        return configured.Length > 0 ? configured : [fallback];
    }

    private void PopulateChoiceButtons(
        IEnumerable<string> values,
        IDictionary<string, TouchButton> destination,
        TableLayoutPanel choices,
        Action<string> onClick,
        string groupName,
        bool useBalancedGrid)
    {
        foreach (Control previewControl in choices.Controls.Cast<Control>().ToArray())
        {
            previewControl.Dispose();
        }
        choices.Controls.Clear();
        destination.Clear();

        var valueList = values.ToList();
        var (columnCount, rowCount) = useBalancedGrid
            ? CalculateBalancedGrid(valueList.Count)
            : (Math.Max(1, valueList.Count), 1);
        choices.ColumnCount = columnCount;
        choices.RowCount = rowCount;
        choices.ColumnStyles.Clear();
        choices.RowStyles.Clear();
        for (var column = 0; column < columnCount; column++)
        {
            choices.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / columnCount));
        }
        for (var row = 0; row < rowCount; row++)
        {
            choices.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / rowCount));
        }

        for (var index = 0; index < valueList.Count; index++)
        {
            var value = valueList[index];
            var button = new TouchButton
            {
                Text = value,
                Tag = value,
                Dock = DockStyle.Fill,
                Margin = useBalancedGrid ? new Padding(5) : new Padding(6, 2, 6, 2)
            };
            button.Click += async (_, _) =>
            {
                var logTask = LogButtonTouchAsync(groupName, value);
                onClick(value);
                await logTask;
            };
            destination[value] = button;
            choices.Controls.Add(button, index % columnCount, index / columnCount);
            UiTextLayout.Attach(button);
        }
    }

    private static (int Columns, int Rows) CalculateBalancedGrid(int itemCount, double targetGridAspect = 1.5)
    {
        if (itemCount <= 1)
        {
            return (1, 1);
        }

        var bestColumns = itemCount;
        var bestRows = 1;
        var bestScore = double.MaxValue;

        for (var rows = 1; rows <= itemCount; rows++)
        {
            var columns = (itemCount + rows - 1) / rows;
            var emptyCells = (columns * rows) - itemCount;
            var emptyRatio = (double)emptyCells / itemCount;
            var gridAspect = (double)columns / rows;
            var aspectDifference = Math.Abs(Math.Log(gridAspect / targetGridAspect));
            var score = (emptyRatio * 2D) + aspectDifference;

            if (score < bestScore)
            {
                bestScore = score;
                bestColumns = columns;
                bestRows = rows;
            }
        }

        return (bestColumns, bestRows);
    }


    private void RefreshModelIssues()
    {
        // Unknown models use the shared defect choices.
        var applicable = _settings.InspectionOptions.GetActiveIssueTypes(_selectedModel);
        var model = _selectedModel is null ? null : _settings.ResolveModelProtocolValue(_selectedModel);
        if (string.Equals(_issueButtonModel, model, StringComparison.OrdinalIgnoreCase) &&
            _issueTypes.SequenceEqual(applicable)) return;
        _issueButtonModel = model;
        _issueTypes = applicable;
        PopulateIssueButtons();
    }

    private void PopulateIssueButtons()
    {
        foreach (Control previewControl in _issuesFlow.Controls.Cast<Control>().ToArray())
        {
            previewControl.Dispose();
        }
        _issuesFlow.Controls.Clear();
        _issueButtons.Clear();

        foreach (var issue in _issueTypes)
        {
            var button = new TouchButton(LoadIssuePhoto(issue.Code))
            {
                Name = "_issueCode" + issue.Code,
                Text = GetIssueDisplayName(issue),
                Tag = issue,
                Size = new Size(250, 105),
                SelectedBackColor = Red
            };
            button.Click += async (_, _) =>
            {
                var logTask = LogButtonTouchAsync("ISSUE TYPE", issue.Name);
                ToggleIssue(issue);
                await logTask;
            };
            _issueButtons[issue.Code] = button;
            _issuesFlow.Controls.Add(button);
            UiTextLayout.Attach(button, minimumFontScale: 0.6F);
        }

        LayoutIssueButtons();
    }

    private Bitmap? LoadIssuePhoto(int code)
    {
        var model = _issueButtonModel;
        if (string.IsNullOrEmpty(model) || model.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return null;
        var path = Path.Combine(AppPaths.DefectImages(_settingsStore.Root), model + code.ToString("D2", CultureInfo.InvariantCulture) + ".png");
        if (!File.Exists(path)) return null;

        try
        {
            using var file = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var image = Image.FromStream(file, useEmbeddedColorManagement: false, validateImageData: true);
            return new Bitmap(image); // Keep a detached copy so the file can be replaced while MDRS is open.
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException
                                      or ExternalException or OutOfMemoryException)
        {
            return null;
        }
    }

    private string GetIssueDisplayName(IssueTypeDefinition issue)
    {
        var english = issue.Name.Trim();
        var localized = issue.GetDisplayName(_uiLanguage.Language);

        // Keep the configured English name first. Missing or identical translations need only one line.
        return string.Equals(english, localized, StringComparison.OrdinalIgnoreCase)
            ? english : $"{english}\r\n({localized})";
    }

    private void UpdateIssueDisplayNames()
    {
        foreach (var button in _issueButtons.Values)
            if (button.Tag is IssueTypeDefinition issue) button.Text = GetIssueDisplayName(issue);
    }

    private void LayoutIssueButtons()
    {
        var buttons = _issuesFlow.Controls.OfType<TouchButton>().ToArray();
        if (buttons.Length == 0 || _issuesFlow.ClientSize.Width <= 0 || _issuesFlow.ClientSize.Height <= 0)
        {
            return;
        }

        const int spacing = 3;
        var availableWidth = Math.Max(1, _issuesFlow.ClientSize.Width - _issuesFlow.Padding.Horizontal);
        var availableHeight = Math.Max(1, _issuesFlow.ClientSize.Height - _issuesFlow.Padding.Vertical);
        // Prefer wide touch targets while balancing empty cells against the actual panel shape.
        const double targetButtonAspect = 1.6;
        var (columns, rows) = CalculateBalancedGrid(buttons.Length,
            availableWidth / (double)availableHeight / targetButtonAspect);
        var slotWidth = Math.Max(1, availableWidth / columns);
        var slotHeight = Math.Max(1, availableHeight / rows);

        _issuesFlow.SuspendLayout();
        try
        {
            _issuesFlow.AutoScroll = false;
            _issuesFlow.FlowDirection = FlowDirection.LeftToRight;
            _issuesFlow.WrapContents = true;
            for (var index = 0; index < buttons.Length; index++)
            {
                var button = buttons[index];
                button.Margin = new Padding(spacing);
                button.Size = new Size(
                    Math.Max(1, slotWidth - (spacing * 2)),
                    Math.Max(1, slotHeight - (spacing * 2)));
                _issuesFlow.SetFlowBreak(button, (index + 1) % columns == 0);
            }
        }
        finally { _issuesFlow.ResumeLayout(true); }
    }


    private async void OnModelSelected(string value)
    {
        if (!ProductInputAvailable || _settingsDialogOpen) return;
        var model = _settings.FindModelMapping(value);
        if (model is null || string.Equals(value, _selectedModel, StringComparison.OrdinalIgnoreCase)) return;
        _modelChangeInProgress = true;
        UpdateUiState();
        try
        {
            var snapshot = CreateSettingsSnapshot();
            snapshot.ManualProductionModel = model.Protocol.Trim();
            if (await SaveSettingsSnapshotAsync(snapshot, "MODEL", "ProductionModelChangeFailed") is not null) return;
            _settings.ManualProductionModel = snapshot.ManualProductionModel;
            ResetInspection(preserveFeedback: true);
            SetFeedback($"PRODUCTION MODEL SAVED - {model.Display.Trim()}", Blue);
            await LogSettingsChangeAsync("Info", "ProductionModelChanged", model.Protocol);
        }
        finally
        {
            _modelChangeInProgress = false;
            if (!_closing && !IsDisposed) UpdateUiState();
        }
    }

    private void OnSizeSelected(string value)
    {
        if (_selectedModel is null || !ProductInputAvailable) return;
        _selectedSize = ToggleValue(_selectedSize, value);
        _selectedSide = null;
        _selectedIssueCodes.Clear();
        UpdateUiState();
    }

    private void OnSideSelected(string value)
    {
        if (_selectedSize is null || !ProductInputAvailable) return;
        _selectedSide = ToggleValue(_selectedSide, value);
        _selectedIssueCodes.Clear();
        UpdateUiState();
    }

    private static string? ToggleValue(string? current, string requested) =>
        string.Equals(current, requested, StringComparison.OrdinalIgnoreCase) ? null : requested;

    private void ToggleIssue(IssueTypeDefinition issue)
    {
        if (!ProductInputAvailable || !IsInformationReady() || !_issueTypes.Contains(issue)) return;
        if (!_selectedIssueCodes.Remove(issue.Code))
        {
            if (_selectedIssueCodes.Count >= 3)
            {
                SetFeedback("A maximum of three issue types can be selected.", Amber);
                return;
            }
            _selectedIssueCodes.Add(issue.Code);
        }
        UpdateUiState();
    }

    private bool IsInformationReady() =>
        _selectedModel is not null && _selectedSize is not null && _selectedSide is not null;

    private void ResetInspection(bool preserveFeedback = false)
    {
        _selectedModel = _settings.FindModelMapping(_settings.ManualProductionModel)?.Display.Trim();
        _selectedSize = null;
        _selectedSide = null;
        _selectedIssueCodes.Clear();
        if (!preserveFeedback) SetFeedback("Select MODEL, SIZE, SIDE, and ISSUE TYPE.", Navy);
        UpdateUiState();
    }

    private async Task SaveInspectionAsync()
    {
        if (!ProductInputAvailable || !IsInformationReady() || _selectedIssueCodes.Count == 0) return;
        _saveInProgress = true;
        UpdateUiState();
        try
        {
            await CommitDefectAsync();
        }
        finally
        {
            _saveInProgress = false;
            UpdateUiState();
        }
    }

    private async Task CommitDefectAsync()
    {
        try
        {
            var result = new InspectionResult
            {
                Mode = RunMode.Manual,
                WorkstationNumber = InspectionProtocol.Number(_settings.WorkstationNumber, "Workstation ID", 2, 99, allowUnavailable: true),
                LineNumber = InspectionProtocol.Number(_settings.LineNumber, "Line", 2, 99, allowUnavailable: true),
                MachineNumber = NotAvailableValue,
                Robot = NotAvailableValue,
                Model = _settings.ResolveModelProtocolValue(_selectedModel!),
                Size = _settings.ResolveSizeProtocolValue(_selectedSize!),
                Side = _settings.ResolveSideProtocolValue(_selectedSide!),
                IssueCodes = _selectedIssueCodes.Order().ToArray(),
                LastId = NotAvailableValue,
                Season = NotAvailableValue,
                Count = NotAvailableValue,
                ColorCode = NotAvailableValue,
                InDate = NotAvailableValue,
                OutDate = NotAvailableValue
            };
            await _saveDefect(result, _lifetime.Token);
        }
        catch (Exception error)
        {
            var detail = ExceptionText.English(error);
            SetFeedback($"SAVE FAILED - {detail}", Red);
            await Task.WhenAll(
                ShowSaveBannerAsync("SAVE FAILED", Red, TimeSpan.FromSeconds(2)),
                LogSettingsChangeAsync("Error", "DefectSaveFailed", detail));
            return;
        }
        ResetInspection(preserveFeedback: true);
        SetFeedback("SAVED - DB Server", Green);
        await RefreshProductionCountAsync();
        await ShowSaveBannerAsync("SAVE COMPLETED", Green, TimeSpan.FromSeconds(1));
    }

    private async Task ShowSaveBannerAsync(string text, Color color, TimeSpan duration)
    {
        if (_closing || IsDisposed) return;
        PositionCompletionBanner();
        _saveCompletionBanner.Text = text;
        _saveCompletionBanner.BackColor = color;
        _saveCompletionBanner.Visible = true;
        _saveCompletionBanner.BringToFront();
        try { await Task.Delay(duration, _lifetime.Token); }
        catch (OperationCanceledException) when (_closing) { }
        finally { if (!IsDisposed) _saveCompletionBanner.Visible = false; }
    }

    private void PositionCompletionBanner()
    {
        const int margin = 60;
        var height = Math.Clamp(ClientSize.Height / 4, 170, 230);
        _saveCompletionBanner.Bounds = new Rectangle(margin, Math.Max(0, (ClientSize.Height - height) / 2),
            Math.Max(1, ClientSize.Width - margin * 2), height);
    }

    private void UpdateUiState()
    {
        RefreshModelIssues();
        UpdateIssueDisplayNames();
        var available = ProductInputAvailable;
        var informationReady = IsInformationReady();

        SetButtonsEnabled(_modelButtons.Values, available);
        SetButtonsEnabled(_sizeButtons.Values, available && _selectedModel is not null);
        SetButtonsEnabled(_sideButtons.Values, available && _selectedSize is not null);
        SetButtonsEnabled(_issueButtons.Values, available && informationReady);

        var modelState = ResolveStepState(true, _selectedModel is not null);
        var sizeState = ResolveStepState(_selectedModel is not null, _selectedSize is not null);
        var sideState = ResolveStepState(_selectedSize is not null, _selectedSide is not null);
        var issueState = ResolveStepState(informationReady, _selectedIssueCodes.Count > 0);
        ApplyChoiceGroupState("MODEL", modelState);
        ApplyChoiceGroupState("SIZE", sizeState);
        ApplyChoiceGroupState("SIDE", sideState);
        ApplyIssuePanelState(issueState);

        SetButtonsRequired(_modelButtons.Values, modelState == StepVisualState.Current);
        SetButtonsRequired(_sizeButtons.Values, sizeState == StepVisualState.Current);
        SetButtonsRequired(_sideButtons.Values, sideState == StepVisualState.Current);
        SetButtonsRequired(_issueButtons.Values, issueState == StepVisualState.Current);
        ApplySelected(_modelButtons, _selectedModel);
        ApplySelected(_sizeButtons, _selectedSize);
        ApplySelected(_sideButtons, _selectedSide);
        foreach (var (code, button) in _issueButtons) button.Selected = _selectedIssueCodes.Contains(code);

        _processValue.Text = _settings.ProcessName;
        _lineFixedValue.Text = _settings.LineNumber;
        _workstationValue.Text = _settings.WorkstationNumber;
        _progressValue.Text = $"{CalculateProgress()}/{ProgressTotal}";
        _issueCount.Text = $"SELECTED  {_selectedIssueCodes.Count}/3";
        _settingsButton.Enabled = available;
        _englishButton.Enabled = _vietnameseButton.Enabled = available;
        _englishButton.Selected = _uiLanguage.Language == "en";
        _vietnameseButton.Selected = _uiLanguage.Language == "vi";
        _cancelButton.Enabled = available;
        _saveButton.Enabled = available && informationReady && _selectedIssueCodes.Count > 0;
        _saveButton.Selected = _saveButton.Enabled;
        ScheduleSummaryTitleFit();
    }

    private int CalculateProgress() => (_selectedModel is null ? 0 : 1) + (_selectedSize is null ? 0 : 1) +
        (_selectedSide is null ? 0 : 1) + (_selectedIssueCodes.Count == 0 ? 0 : 1);

    private static StepVisualState ResolveStepState(bool prerequisiteMet, bool completed) =>
        completed ? StepVisualState.Completed : prerequisiteMet ? StepVisualState.Current : StepVisualState.Locked;

    private async Task UpdateHealthAsync()
    {
        if (_closing || _healthCheckRunning) return;
        _healthCheckRunning = true;
        var mes = _settings.Mes;
        try
        {
            await _checkMes(_lifetime.Token);
            if (!_closing && !IsDisposed && ReferenceEquals(mes, _settings.Mes)) SetStatus(_mesStatus, "DB Server", Green);
        }
        catch (OperationCanceledException) when (_closing) { }
        catch (Exception)
        {
            if (!_closing && !IsDisposed && ReferenceEquals(mes, _settings.Mes)) SetStatus(_mesStatus, "DB Server", Red);
        }
        finally { _healthCheckRunning = false; }
    }

    private void UpdateClock()
    {
        _clockLabel.Text = DateTime.Now.ToString("yyyy-MM-dd\nHH:mm:ss");
        if (IsHandleCreated) _ = RefreshProductionCountAsync();
    }

    private async void HandleFormClosing(object? sender, FormClosingEventArgs args)
    {
        if (_shutdownComplete) return;
        args.Cancel = true;
        if (_closing) return;
        _closing = true;
        _clockTimer.Stop();
        _healthTimer.Stop();
        _productionDashboard?.Close();
        UpdateUiState();
        try
        {
            while (_saveInProgress || _modelChangeInProgress || _languageChangeInProgress) await Task.Delay(25);
            await _lifetime.CancelAsync();
            while (_healthCheckRunning || _productionCountRefreshing || _productionDashboardLoads > 0) await Task.Delay(25);
        }
        finally
        {
            _shutdownComplete = true;
            if (!IsDisposed && IsHandleCreated) BeginInvoke(new Action(Close));
        }
    }


    private AppSettings CreateSettingsSnapshot() =>
        System.Text.Json.JsonSerializer.Deserialize<AppSettings>(System.Text.Json.JsonSerializer.Serialize(_settings))
        ?? throw new InvalidOperationException("Unable to copy application settings.");

    private async Task<SettingsApplyResult?> SaveSettingsSnapshotAsync(AppSettings snapshot, string section, string failureEvent)
    {
        try
        {
            await _settingsStore.SaveSettingsAsync(snapshot, _lifetime.Token);
            return null;
        }
        catch (Exception error)
        {
            SetFeedback($"{section} SETTING FAILED - {ExceptionText.English(error)}", Red);
            await LogSettingsChangeAsync("Error", failureEvent, ExceptionText.English(error));
            return new SettingsApplyResult(false, $"{section} was not saved. {ExceptionText.English(error)}");
        }
    }


    private async Task<SettingsApplyResult> ApplyShiftScheduleAsync(ShiftSchedule schedule)
    {
        if (!ShiftSchedule.IsValid(schedule)) return new(false, "SHIFT 1 must start before SHIFT 2.");
        var snapshot = CreateSettingsSnapshot();
        snapshot.ShiftSchedule = schedule;
        var failure = await SaveSettingsSnapshotAsync(snapshot, "SHIFT TIMES", "ShiftScheduleChangeFailed");
        if (failure is not null) return failure;
        _settings.ShiftSchedule = schedule;
        await RefreshProductionCountAsync();
        await LogSettingsChangeAsync("Info", "ShiftScheduleChanged",
            $"Enabled={schedule.Enabled}, Shift1={schedule.Shift1Start:HH:mm}, Shift2={schedule.Shift2Start:HH:mm}");
        return new(true, "SHIFT TIMES saved and applied.");
    }

    private async Task LogSettingsChangeAsync(string level, string eventName, string message)
    {
        try { await _logger.WriteSystemAsync(level, eventName, message, _lifetime.Token); }
        catch { /* A diagnostic failure cannot roll back an already-saved setting. */ }
    }


    private async Task<SettingsApplyResult> ApplyBasicInformationAsync(
        string processName, string lineNumber, string machineNumber, string workstationId)
    {
        if (!BasicInformationRules.TryNormalize(processName, lineNumber, machineNumber, workstationId,
                out var values, out var validationError))
        {
            SetFeedback($"BASIC INFORMATION SETTING FAILED - {validationError}", Red);
            return new SettingsApplyResult(false, validationError);
        }
        var identityChanged = !BasicInformationRules.TryNormalize(_settings.ProcessName, _settings.LineNumber,
            _settings.MachineNumber, _settings.WorkstationNumber, out var oldIdentity, out _) || oldIdentity != values;
        var previous = $"Process={_settings.ProcessName}; Line={_settings.LineNumber}; WorkstationId={_settings.WorkstationNumber}";
        var snapshot = CreateSettingsSnapshot();
        snapshot.ProcessName = values!.ProcessName;
        snapshot.LineNumber = values.LineNumber;
        snapshot.MachineNumber = values.MachineNumber;
        snapshot.WorkstationNumber = values.WorkstationId;
        snapshot.Workstations = [values.WorkstationId];
        var failure = await SaveSettingsSnapshotAsync(snapshot, "BASIC INFORMATION", "BasicInformationChangeFailed");
        if (failure is not null) return failure;
        _settings.ProcessName = snapshot.ProcessName;
        _settings.LineNumber = snapshot.LineNumber;
        _settings.MachineNumber = snapshot.MachineNumber;
        _settings.WorkstationNumber = snapshot.WorkstationNumber;
        _settings.Workstations = snapshot.Workstations;
        if (identityChanged)
            ResetInspection(preserveFeedback: true);
        SetFeedback($"BASIC INFORMATION SAVED - LINE {values.LineNumber} | WORKSTATION ID {values.WorkstationId}", Blue);
        UpdateUiState();

        await LogSettingsChangeAsync("Info", "BasicInformationChanged",
            $"{previous} -> Process={values.ProcessName}; Line={values.LineNumber}; WorkstationId={values.WorkstationId}");
        return new SettingsApplyResult(true, "BASIC INFORMATION saved and applied.");
    }


    private void ScheduleSummaryTitleFit()
    {
        if (_settings is null || _summaryTitleFitPending || !IsHandleCreated || IsDisposed || Disposing) return;
        _summaryTitleFitPending = true;
        BeginInvoke(new Action(() =>
        {
            _summaryTitleFitPending = false;
            FitMainScreenLayout();
        }));
    }

    private void FitSummaryTitles()
    {
        if (_fittingSummaryTitles || IsDisposed || Disposing || !IsHandleCreated || _summaryLayout.Width < 100) return;
        _fittingSummaryTitles = true;
        try
        {
            FitMainHeaderColumns();
            (Label Top, Label Bottom, TableLayoutPanel TopLayout, TableLayoutPanel BottomLayout,
                Label Value, Label OtherValue)[] pairs =
            {
                (_processTitle, _lastIdTitle, _processSummary, _lastIdSummary, _processValue, _lastIdValue),
                (_workstationTitle, _seasonTitle, _workstationSummary, _seasonSummary, _workstationValue, _seasonValue),
                (_lineGroupTitle, _colorCodeTitle, _lineGroup, _colorCodeSummary, _lineFixedValue, _colorCodeValue),
                (_machineGroupTitle, _progressTitle, _machineGroup, _progressSummary, _machineFixedValue, _progressValue)
            };
            var scale = MainLayoutScale;
            var gaps = pairs.Select(pair => pair.TopLayout.Parent!.Margin.Horizontal).ToArray();
            using var countTitleGraphics = _totalCountTitle.CreateGraphics();
            using var countValueGraphics = _totalCountValue.CreateGraphics();
            using var countValueFont = UiTextLayout.CreateOriginalFont(_totalCountValue);
            using var minimumCountFont = UiTextLayout.CreateMinimumFont(_totalCountValue);
            var fourDigitWidth = TextRenderer.MeasureText(countValueGraphics, "8888", countValueFont, Size.Empty,
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
            var countValueWidth = Math.Max(fourDigitWidth, UiTextLayout.MeasureSingleLine(_totalCountValue, minimumCountFont).Width) +
                _totalCountValue.Padding.Horizontal + (float)Math.Ceiling(16F * scale);
            var countValueAndGap = countValueWidth + _totalCountSummary.Margin.Horizontal;
            var values = pairs.Select(pair =>
            {
                using var valueFont = UiTextLayout.CreateMinimumFont(pair.Value);
                using var otherFont = UiTextLayout.CreateMinimumFont(pair.OtherValue);
                var valueWidth = UiTextLayout.MeasureSingleLine(pair.Value, valueFont).Width + pair.Value.Padding.Horizontal + 4;
                if (pair.Value == _processValue)
                {
                    using var graphics = pair.Value.CreateGraphics();
                    var longestWord = pair.Value.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                        .Select(word => TextRenderer.MeasureText(graphics, word, valueFont, Size.Empty,
                            TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width).DefaultIfEmpty(60).Max();
                    valueWidth = Math.Min(valueWidth, longestWord + pair.Value.Padding.Horizontal + 6);
                }
                return Math.Max(valueWidth, UiTextLayout.MeasureSingleLine(pair.OtherValue, otherFont).Width +
                    pair.OtherValue.Padding.Horizontal + 4);
            }).ToArray();

            int CodeWidth(Label value, string sample)
            {
                using var graphics = value.CreateGraphics();
                using var compact = UiTextLayout.CreateMinimumFont(value);
                return TextRenderer.MeasureText(graphics, sample, compact, Size.Empty,
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width + value.Padding.Horizontal + 4;
            }
            int[] codeWidths =
            [
                CodeWidth(_lastIdValue, "8888"),
                Math.Max(CodeWidth(_workstationValue, "88"), CodeWidth(_seasonValue, "HO88")),
                Math.Max(CodeWidth(_lineFixedValue, "88"), CodeWidth(_colorCodeValue, "W0")),
                Math.Max(CodeWidth(_machineFixedValue, "88"), CodeWidth(_progressValue, $"{ProgressTotal}/{ProgressTotal}"))
            ];
            (float[] Groups, float LastId) CaptionWidths(float size)
            {
                using var font = new Font(_processTitle.Font.FontFamily, size, FontStyle.Bold);
                float Width(Label label) => UiTextLayout.MeasureSingleLine(label, font).Width + label.Padding.Horizontal + 4;
                var countTitleWidth = TextRenderer.MeasureText(countTitleGraphics, _totalCountTitle.Text, font,
                    Size.Empty, TextFormatFlags.NoPrefix).Width + _totalCountTitle.Padding.Horizontal + 4;
                return ([
                    Math.Max(Width(_processTitle), countTitleWidth),
                    .. pairs.Skip(1).Select(pair => Math.Max(Width(pair.Top), Width(pair.Bottom)))
                ], Width(_lastIdTitle));
            }
            float[] MinimumWidths((float[] Groups, float LastId) captions)
            {
                var widths = captions.Groups.Select((width, index) => width + values[index] + 2).ToArray();
                widths[0] += countValueAndGap + captions.LastId;
                return widths;
            }

            // On narrow displays, reserve the count and give the summary room for the current values.
            var contentWidth = Math.Max(1, _contentLayout.ClientSize.Width - _contentLayout.Padding.Horizontal);
            var minimumLeft = MinimumWidths(CaptionWidths(8F)).Sum() + gaps.Sum() + _productLayout.Margin.Horizontal + 4;
            var leftPercent = Math.Clamp(minimumLeft * 100F / contentWidth, 48F, 70F);
            SetColumnWidth(_contentLayout, 0, leftPercent);
            SetColumnWidth(_contentLayout, 1, 100F - leftPercent);
            _contentLayout.PerformLayout();
            var available = Math.Max(1, _summaryLayout.ClientSize.Width - _summaryLayout.Padding.Horizontal - gaps.Sum());
            var size = 10F;
            var captions = CaptionWidths(size);
            var minimums = MinimumWidths(captions);
            while (size > 7.5F && minimums.Sum() > available)
            {
                size -= 0.25F;
                captions = CaptionWidths(size);
                minimums = MinimumWidths(captions);
            }

            var processCaptionExtra = Math.Max(0, 80F * scale - captions.Groups[0]);
            var valueExtra = values.Select((width, index) => Math.Max(0, codeWidths[index] - width)).ToArray();
            var remaining = Math.Max(0, available - minimums.Sum());
            var preferredExtra = processCaptionExtra + valueExtra.Sum();
            var fit = preferredExtra > 0 ? Math.Min(1F, remaining / preferredExtra) : 1F;
            // Share the surplus between LAST ID and the three paired value columns.
            var extraPerGroup = Math.Max(0, remaining - preferredExtra) / pairs.Length;
            var widths = minimums.Select((minimum, index) => minimum + fit * valueExtra[index] + extraPerGroup).ToArray();
            widths[0] += fit * processCaptionExtra;
            var processCaptionWidth = captions.Groups[0] + fit * processCaptionExtra;
            SetColumnWidth(_totalCountSummary, 0, processCaptionWidth);
            SetColumnWidth(_tagIdentityLayout, 0, processCaptionWidth + countValueAndGap);
            var total = widths.Sum() + gaps.Sum();
            for (var index = 0; index < pairs.Length; index++)
            {
                var percent = (widths[index] + gaps[index]) * 100F / total;
                SetColumnWidth(_summaryLayout, index, percent);
                SetColumnWidth(_tagInfoLayout, index, percent);
            }
            _summaryLayout.PerformLayout();
            _tagInfoLayout.PerformLayout();
            if (Math.Abs(_totalCountTitle.Font.Size - size) > 0.05F)
                _totalCountTitle.Font = new Font(_totalCountTitle.Font.FontFamily, size, FontStyle.Bold);
            for (var index = 0; index < pairs.Length; index++)
            {
                var pair = pairs[index];
                foreach (var label in new[] { pair.Top, pair.Bottom })
                {
                    if (Math.Abs(label.Font.Size - size) > 0.05F) label.Font = new Font(label.Font.FontFamily, size, FontStyle.Bold);
                    label.TextAlign = ContentAlignment.MiddleLeft;
                    label.AutoEllipsis = false;
                }
                if (index == 0)
                {
                    SetColumnWidth(pair.TopLayout, 0, processCaptionWidth);
                    SetColumnWidth(pair.BottomLayout, 0, captions.LastId);
                    continue;
                }
                var maximum = Math.Max(1, Math.Min(pair.TopLayout.Width, pair.BottomLayout.Width) - values[index] - fit * valueExtra[index]);
                var width = Math.Min(maximum, captions.Groups[index]);
                SetColumnWidth(pair.TopLayout, 0, width);
                SetColumnWidth(pair.BottomLayout, 0, width);
            }
            var selectionWidth = Math.Max(80F * scale, new[] { _modelTitle, _sideTitle }
                .Max(label => UiTextLayout.MeasureSingleLine(label).Width + label.Padding.Horizontal + 6));
            foreach (var row in new[] { _modelGroup, _sideGroup }) SetColumnWidth(row, 0, selectionWidth);
            FitIssueHeading(scale);
        }
        finally { _fittingSummaryTitles = false; }
    }

    private static void SetColumnWidth(TableLayoutPanel layout, int index, float width)
    {
        if (Math.Abs(layout.ColumnStyles[index].Width - width) > 0.1F) layout.ColumnStyles[index].Width = width;
    }

    private void FitIssueHeading(float scale)
    {
        // Give counts/statuses enough room for complete words, then let a long heading use a second line.
        var labels = new[] { _issueTitle, _issueCount, _issueStepStatus };
        var weights = new[] { 58F, 22F, 20F };
        var available = Math.Max(1, _issueHeading.ClientSize.Width);
        var minimums = labels.Select(label =>
        {
            using var graphics = label.CreateGraphics();
            using var font = UiTextLayout.CreateMinimumFont(label);
            return (float)label.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(word => TextRenderer.MeasureText(graphics, word, font, Size.Empty,
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width).DefaultIfEmpty(0).Max() +
                label.Padding.Horizontal + label.Margin.Horizontal + 6;
        }).ToArray();
        var extras = weights.Select((weight, index) => Math.Max(0, available * weight / 100F - minimums[index])).ToArray();
        var extraTotal = extras.Sum();
        var remaining = Math.Max(0, available - minimums.Sum());
        var widths = minimums.Select((minimum, index) => minimum + remaining *
            (extraTotal > 0.1F ? extras[index] / extraTotal : weights[index] / 100F)).ToArray();
        var total = widths.Sum();
        for (var index = 0; index < labels.Length; index++) SetColumnWidth(_issueHeading, index, widths[index] * 100F / total);
        _issueHeading.PerformLayout();
        var height = labels.Max(label =>
        {
            using var graphics = label.CreateGraphics();
            using var font = UiTextLayout.CreateMinimumFont(label);
            return TextRenderer.MeasureText(graphics, label.Text, font,
                new Size(Math.Max(1, label.ClientSize.Width - label.Padding.Horizontal - 2), int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + label.Margin.Vertical + label.Padding.Vertical + 4;
        });
        var rowHeight = Math.Max(58F * scale, height + _issueHeading.Margin.Vertical);
        if (Math.Abs(_issueOuter.RowStyles[0].Height - rowHeight) > 0.1F) _issueOuter.RowStyles[0].Height = rowHeight;
    }


    private static void SetButtonsEnabled(IEnumerable<TouchButton> buttons, bool enabled)
    {
        foreach (var button in buttons)
        {
            button.Enabled = enabled;
        }
    }

    private static void SetButtonsRequired(IEnumerable<TouchButton> buttons, bool required)
    {
        foreach (var button in buttons)
        {
            button.Required = required;
        }
    }


    private void ApplyChoiceGroupState(string title, StepVisualState state)
    {
        if (!_choiceGroupVisuals.TryGetValue(title, out var visual))
        {
            return;
        }

        var (borderColor, backgroundColor, titleColor) = state switch
        {
            StepVisualState.Current => (Blue, Color.FromArgb(239, 245, 255), Color.FromArgb(30, 85, 196)),
            StepVisualState.Completed => (Green, Color.FromArgb(240, 250, 246), Color.FromArgb(20, 128, 82)),
            _ => (Color.FromArgb(162, 171, 186), Color.FromArgb(238, 241, 245), Color.FromArgb(101, 111, 128))
        };

        visual.Border.BackColor = borderColor;
        visual.Content.BackColor = backgroundColor;
        if (visual.Heading is not null)
        {
            visual.Heading.BackColor = backgroundColor;
        }
        visual.Title.BackColor = backgroundColor;
        visual.Title.ForeColor = titleColor;
        visual.Choices.BackColor = backgroundColor;
        ApplyStepStatus(visual.Status, state);
    }

    private void ApplyIssuePanelState(StepVisualState state)
    {
        ApplyStepStatus(_issueStepStatus, state);
        if (_issuePanelVisual is not { } visual)
        {
            return;
        }

        var (borderColor, backgroundColor, titleColor) = state switch
        {
            StepVisualState.Current => (Blue, Color.FromArgb(239, 245, 255), Color.FromArgb(30, 85, 196)),
            StepVisualState.Completed => (Green, Color.FromArgb(240, 250, 246), Color.FromArgb(20, 128, 82)),
            _ => (Color.FromArgb(162, 171, 186), Color.FromArgb(238, 241, 245), Color.FromArgb(101, 111, 128))
        };

        visual.Border.BackColor = borderColor;
        visual.Content.BackColor = backgroundColor;
        visual.Heading.BackColor = backgroundColor;
        visual.Title.BackColor = backgroundColor;
        visual.Title.ForeColor = titleColor;
        visual.Flow.BackColor = backgroundColor;
        _issueCount.BackColor = backgroundColor;
    }

    private static void ApplyStepStatus(Label label, StepVisualState state)
    {
        var (text, backColor) = state switch
        {
            StepVisualState.Current => ("SELECT NOW", Blue),
            StepVisualState.Completed => ("DONE", Green),
            _ => ("LOCKED", Color.FromArgb(101, 111, 128))
        };
        label.Text = text;
        label.BackColor = backColor;
        label.ForeColor = Color.White;
    }

    private static void ApplySelected(IReadOnlyDictionary<string, TouchButton> buttons, string? selected)
    {
        foreach (var item in buttons)
        {
            item.Value.Selected = string.Equals(item.Key, selected, StringComparison.OrdinalIgnoreCase);
        }
    }


    private static void SetStatus(Label label, string text, Color color)
    {
        if (string.Equals(label.Text, text, StringComparison.Ordinal) && label.BackColor.ToArgb() == color.ToArgb())
        {
            return;
        }

        label.Text = text;
        label.BackColor = color;
    }

    private void SetFeedback(string message, Color color)
    {
        _feedback.Text = message;
        _feedback.ForeColor = color;
    }

    private async Task LogButtonTouchAsync(string group, string button)
    {
        // Record pre-change selections for support; never include settings passwords in action text.
        var record = new ButtonTouchRecord(
            DateTimeOffset.Now,
            _settings.WorkstationNumber,
            "Manual",
            group,
            button,
            $"{CalculateProgress()}/{ProgressTotal}",
            _settings.LineNumber,
            string.Empty,
            string.Empty,
            _selectedModel ?? string.Empty,
            _selectedSize ?? string.Empty,
            _selectedSide ?? string.Empty,
            string.Join('|', _selectedIssueCodes.OrderBy(code => code)));

        try
        {
            await _logger.WriteButtonTouchAsync(record);
        }
        catch (Exception exception)
        {
            try
            {
                await _logger.WriteSystemAsync(
                    "Error",
                    "ButtonTouchLogFailed",
                    $"{group}/{button}: {ExceptionText.English(exception)}");
            }
            catch
            {
                // A logging failure must never block an operator action.
            }
        }
    }


    private async Task RefreshProductionCountAsync()
    {
        if (_production is null || _productionCountRefreshing || _closing) return;
        _productionCountRefreshing = true;
        try
        {
            var schedule = _settings.ShiftSchedule;
            var period = schedule.GetPeriod(DateTimeOffset.Now);
            var count = schedule.Enabled
                ? await _production.GetCountAsync(period, _lifetime.Token)
                : await _production.GetTotalCountAsync(_lifetime.Token);
            if (!_closing && schedule == _settings.ShiftSchedule &&
                (!schedule.Enabled || period == schedule.GetPeriod(DateTimeOffset.Now)))
                _totalCountValue.Text = count.ToString(CultureInfo.InvariantCulture);
            _productionCountUnavailable = false;
        }
        catch (OperationCanceledException) when (_lifetime.IsCancellationRequested) { }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException)
        {
            if (_closing) return;
            _totalCountValue.Text = "—";
            if (!_productionCountUnavailable)
                await LogSettingsChangeAsync("Warning", "ProductionCountUnavailable", ExceptionText.English(error));
            _productionCountUnavailable = true;
        }
        finally { _productionCountRefreshing = false; }
    }

    private async Task<ProductionDashboard> ReadProductionDashboardAsync(ShiftProductionStore production, DateOnly date,
        CancellationToken cancellationToken)
    {
        _productionDashboardLoads++;
        try { return await Task.Run(() => production.GetDashboardAsync(date, cancellationToken), cancellationToken); }
        finally { _productionDashboardLoads--; }
    }

    private void OpenProductionDashboard()
    {
        if (_production is not { } production || _productionDashboard is not null || _settingsDialogOpen || _clickOnceUpdateDialogOpen || !ProductInputAvailable)
            return;

        var date = DateOnly.FromDateTime(DateTime.Now);
        var equipmentIdentity = $"{_workstationTitle.Text} {_workstationValue.Text}";
        equipmentIdentity = $"{_lineGroupTitle.Text} {_lineFixedValue.Text}  ·  {equipmentIdentity}";
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token);
        var token = cancellation.Token;
        using var dialog = new ProductionDashboardForm(_settings, _uiLanguage, date, equipmentIdentity)
        {
            StartPosition = FormStartPosition.Manual,
            Location = Screen.FromControl(this).WorkingArea.Location
        };
        using var dateTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        async Task LoadReportAsync(DateOnly reportDate)
        {
            try
            {
                var report = await ReadProductionDashboardAsync(production, reportDate, token);
                if (!token.IsCancellationRequested && !dialog.IsDisposed && date == reportDate) dialog.SetReport(report);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException)
            {
                if (token.IsCancellationRequested || dialog.IsDisposed || date != reportDate) return;
                dialog.ShowUnavailable();
                await LogSettingsChangeAsync("Warning", "ProductionDashboardUnavailable", ExceptionText.English(error));
            }
        }

        dialog.Shown += async (_, _) =>
        {
            dateTimer.Start();
            await LoadReportAsync(date);
        };
        dateTimer.Tick += async (_, _) =>
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            if (today == date || token.IsCancellationRequested || dialog.IsDisposed) return;
            date = today;
            dialog.BeginReport(date);
            await LoadReportAsync(date);
        };
        _productionDashboard = dialog;
        try { dialog.ShowDialog(this); }
        finally
        {
            dateTimer.Stop();
            cancellation.Cancel();
            _productionDashboard = null;
        }
    }


    private enum StepVisualState
    {
        Locked,
        Current,
        Completed
    }

    private sealed record ChoiceGroupVisual(
        Panel Border,
        TableLayoutPanel Content,
        TableLayoutPanel? Heading,
        Label Title,
        Label Status,
        TableLayoutPanel Choices);

    private sealed record IssuePanelVisual(
        Panel Border,
        TableLayoutPanel Content,
        TableLayoutPanel Heading,
        Label Title,
        FlowLayoutPanel Flow);
}
