using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using DevExpress.XtraEditors;
using VJ_SIPING_INSPECTOR_SYSTEM.Application;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;
using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

[System.ComponentModel.DesignerCategory("Form")]
// Inspection workflow and UI state; device/storage details are delegated to application services.
public sealed partial class MainForm : XtraForm
{
    private const string NotAvailableValue = "NA";
    private const string LoadingStopCaption = "LOADING STOP";
    private const int LoadingStopCooldownMilliseconds = 5000;
    private static readonly Color Navy = Color.FromArgb(24, 34, 57);
    private static readonly Color Blue = Color.FromArgb(44, 107, 237);
    private static readonly Color Green = Color.FromArgb(24, 170, 107);
    private static readonly Color Amber = Color.FromArgb(241, 160, 45);
    private static readonly Color Red = Color.FromArgb(224, 67, 67);
    private static readonly Color Surface = Color.FromArgb(245, 247, 251);

    private readonly AppSettings _settings = null!;
    private IReadOnlyList<IssueTypeDefinition> _allIssueTypes = [];
    private IReadOnlyList<IssueTypeDefinition> _issueTypes = [];
    private string? _issueButtonModel;
    private readonly JsonSettingsStore _settingsStore = null!;
    private readonly CsvLogService _logger = null!;
    private readonly InspectionSubmissionService _submissionService = null!;
    private readonly IOpcUaPublisher _opcPublisher = null!;
    private readonly IOpcUaPublisher _loadingStopPublisher = null!;
    private readonly IOpcUaPublisher _teamCallPublisher = null!;
    private readonly OpcUaOutboxSender? _outboxSender;
    private readonly TouchButton[] _maintenanceCallButtons;
    private readonly string[] _teamCallNames;
    private readonly Func<CancellationToken, Task>? _resetAuxiliaryOpcConnections;
    private readonly ShiftProductionStore? _production;
    private bool _productionCountRefreshing;
    private bool _productionCountUnavailable;
    private ProductionDashboardForm? _productionDashboard;
    private int _productionDashboardLoads;
    private readonly IRfidReader _rfidReader = null!;
    private readonly ConnectivityProbe _connectivityProbe = null!;
    private readonly CancellationTokenSource _lifetime = new();

    private readonly Dictionary<string, TouchButton> _robotButtons = [];
    private readonly Dictionary<string, TouchButton> _modelButtons = [];
    private readonly Dictionary<string, TouchButton> _sizeButtons = [];
    private readonly Dictionary<string, TouchButton> _sideButtons = [];
    private readonly Dictionary<int, TouchButton> _issueButtons = [];
    private readonly Dictionary<string, ChoiceGroupVisual> _choiceGroupVisuals = [];
    private readonly HashSet<int> _selectedIssueCodes = [];
    private IssuePanelVisual? _issuePanelVisual;

    private string _fixedLineNumber = "1";
    private string _fixedMachineNumber = "1";
    private string? _selectedLine;
    private string? _selectedMachine;
    private string? _selectedRobot;
    private string? _selectedModel;
    private string? _selectedSize;
    private string? _selectedSide;
    private RfidTagData? _currentTag;
    private string? _lastTagFingerprint;
    private string? _lastReceivedRfidRawText;
    private bool? _rawPreviewLayoutVisible;
    private bool _healthCheckRunning;
    private bool _opcConnectionAttempted;
    private string? _lastOpcHealthError;
    private bool _saveInProgress;
    private bool _modeChangeInProgress;
    private bool _modelChangeInProgress;
    private bool _settingsDialogOpen;
    private bool _opcWriteErrorShowing;
    private EmergencyStopConfirmationForm? _emergencyStopDialog;
    private bool _loadingStopInProgress;
    private bool _teamCallInProgress;
    private long _loadingStopAvailableAt;
    private bool _closing;
    private bool _shutdownComplete;
    private bool _languageChangeInProgress;
    private bool _fittingSummaryTitles;
    private bool _summaryTitleFitPending;
    private UiLocalization.Context _uiLanguage = null!;

    public MainForm()
    {
        // Keep this constructor hardware-free so Visual Studio can open the WinForms Designer.
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer,
            true);
        InitializeComponent();
        _maintenanceCallButtons = [_teamCall1Button, _teamCall2Button, _teamCall3Button];
        _teamCallNames = _maintenanceCallButtons.Select(button => button.Subtitle).ToArray();
        ApplyApplicationVersion();
        // Fit longer action captions within the fixed footer height on narrow screens.
        UiTextLayout.Attach(_cancelButton, minimumFontScale: 0.5F);
        UiTextLayout.Attach(_saveButton, minimumFontScale: 0.5F);
        foreach (var button in _maintenanceCallButtons)
            UiTextLayout.Attach(button, singleLine: true, minimumFontScale: 0.65F, fontGroup: _maintenanceCallButtons);
        UiLocalization.Attach(this);
    }

    private void ApplyApplicationVersion()
    {
        // Direct launches use the MIRS assembly version without its Git build suffix.
        var assembly = typeof(MainForm).Assembly;
        var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion.Split('+')[0] ?? assembly.GetName().Version?.ToString(3) ?? "0.0.0";
        if (ClickOnceStartupRegistration.IsDeployed &&
            Version.TryParse(Environment.GetEnvironmentVariable("ClickOnce_CurrentVersion"), out var deploymentVersion))
            version = deploymentVersion.ToString();
        if (Version.TryParse(version, out var displayVersion)) version = FormatDisplayVersion(displayVersion);
        // Show the version only in the window caption; keep the Designer header unchanged.
        Text = $"MIRS - Machine Issue Reporting System v{version}";
    }

    private static string FormatDisplayVersion(Version version) => version is { Build: 0, Revision: >= 0 }
        ? $"{version.Major}.{version.Minor}.{version.Revision}" : version.ToString();

    public MainForm(
        AppSettings settings,
        IReadOnlyList<IssueTypeDefinition> issueTypes,
        JsonSettingsStore settingsStore,
        CsvLogService logger,
        InspectionSubmissionService submissionService,
        IOpcUaPublisher opcPublisher,
        IRfidReader rfidReader,
        ConnectivityProbe connectivityProbe,
        OpcUaOutboxSender? outboxSender = null,
        ShiftProductionStore? production = null,
        Func<CancellationToken, Task>? resetAuxiliaryOpcConnections = null,
        IOpcUaPublisher? loadingStopPublisher = null,
        IOpcUaPublisher? teamCallPublisher = null) : this()
    {
        _settings = settings;
        _allIssueTypes = issueTypes;
        _settingsStore = settingsStore;
        _logger = logger;
        _submissionService = submissionService;
        _opcPublisher = opcPublisher;
        _loadingStopPublisher = loadingStopPublisher ?? opcPublisher;
        _teamCallPublisher = teamCallPublisher ?? opcPublisher;
        _outboxSender = outboxSender;
        _resetAuxiliaryOpcConnections = resetAuxiliaryOpcConnections;
        _production = production;
        if (_production is not null) _totalCountValue.Text = "—";
        _rfidReader = rfidReader;
        _connectivityProbe = connectivityProbe;

        var catalog = UiTextCatalog.Load(_settingsStore.Root);
        _uiLanguage = new(catalog, _settings.Language);
        UiLocalization.SetContext(this, _uiLanguage);
        foreach (var notice in catalog.Notices) _ = LogSettingsChangeAsync("Warning", "UiTextConfigurationNotice", notice);

        InitializeRuntimeControls();
        WireEvents();
        ResetInspection(clearTagFingerprint: true);
    }

    private void InitializeRuntimeControls()
    {
        // Add configuration-driven choices after the static Designer layout has been created.
        _settingsButton.Click += async (_, _) =>
        {
            if (_settingsDialogOpen || !ProductInputAvailable) return;
            _settingsDialogOpen = true;
            try
            {
                var accessLogs = new List<Task> { LogButtonTouchAsync("SYSTEM", "SETTING") };
                if (!SettingsAccess.Request(this, _settings.SettingsPassword, result => accessLogs.Add(LogButtonTouchAsync("SETTING", result))))
                {
                    await Task.WhenAll(accessLogs);
                    return;
                }
                using var settingsForm = new SettingsForm(
                    _settings,
                    button => LogButtonTouchAsync("SETTING", button),
                    inspectionOptionsSaved: ApplyInspectionOptions,
                    applyBasicInformation: values => ApplyBasicInformationAsync(values.ProcessName, values.LineNumber, values.MachineNumber,
                        values.WorkstationId),
                    applyRfid: values => ApplyRfidSettingsAsync(values.MasterBaseUrl, values.Port, values.ReadMode),
                    applyOpcUa: values => ApplyOpcUaSettingsAsync(values.EndpointUrl, values.StandbyEndpointUrl,
                        values.AuthenticationMode, values.UserId, values.Password, values.Enabled),
                    applyMode: async mode =>
                    {
                        await LogButtonTouchAsync("MODE", mode.ToString().ToUpperInvariant());
                        return await SetModeAsync(mode);
                    },
                    applyMainScreenButtons: ApplyMainScreenButtonsAsync,
                    applyShiftSchedule: ApplyShiftScheduleAsync);
                settingsForm.ShowDialog(this);
                await Task.WhenAll(accessLogs);
            }
            finally
            {
                _settingsDialogOpen = false;
                if (!_closing && !IsDisposed) UpdateUiState();
            }
        };
        _emergencyStopButton.Click += async (_, _) => await ConfirmAndSendLoadingStopAsync();
        _loadingStopCooldownTimer.Tick += (_, _) => UpdateEmergencyStopButton();
        UpdateTeamCallNames();
        for (var index = 0; index < _maintenanceCallButtons.Length; index++)
        {
            var button = _maintenanceCallButtons[index];
            var callNumber = index + 1;
            button.Click += async (_, _) => await SendTeamCallAsync(callNumber, button);
            button.TextChanged += (_, _) => ScheduleSummaryTitleFit();
        }
        _maintenanceCallTimer.Tick += (_, _) =>
        {
            _maintenanceCallTimer.Stop();
            _teamCallNotice.Visible = false;
        };
        _cancelButton.Click += async (_, _) =>
        {
            var logTask = LogButtonTouchAsync("ACTION", "CANCEL");
            ResetInspection(clearTagFingerprint: true);
            await logTask;
        };
        _saveButton.Click += async (_, _) =>
        {
            var logTask = LogButtonTouchAsync("ACTION", "SAVE");
            await SaveInspectionAsync();
            await logTask;
        };
        _englishButton.Click += async (_, _) => await ChangeLanguageAsync("en");
        _vietnameseButton.Click += async (_, _) => await ChangeLanguageAsync("vi");
        Resize += (_, _) => PositionCenterBanners();
        _issuesFlow.Resize += (_, _) => LayoutIssueButtons();
        _summaryLayout.SizeChanged += (_, _) => ScheduleSummaryTitleFit();
        _rootLayout.SizeChanged += (_, _) => ScheduleSummaryTitleFit();
        _productLayout.SizeChanged += (_, _) => ScheduleSummaryTitleFit();
        _clockLabel.FontChanged += (_, _) => ScheduleSummaryTitleFit();
        _titleLabel.FontChanged += (_, _) => ScheduleSummaryTitleFit();
        _emergencyStopButton.TextChanged += (_, _) =>
        {
            if (!_loadingStopCooldownTimer.Enabled) ScheduleSummaryTitleFit();
        };
        Shown += (_, _) => ScheduleSummaryTitleFit();
        UiTextLayout.Attach(_titleLabel);
        UiTextLayout.Attach(_clockLabel);
        UiTextLayout.Attach(_processValue);
        UiTextLayout.Attach(_totalCountValue, singleLine: true, minimumFontScale: 0.7F);
        _totalCountValue.TextChanged += (_, _) => ScheduleSummaryTitleFit();
        if (_production is not null)
        {
            foreach (var target in new[] { _totalCountTitle, _totalCountValue })
            {
                target.Cursor = Cursors.Hand;
                target.Click += (_, _) => OpenProductionDashboard();
            }
        }
        InitializeWaitingValueStyles();
        foreach (var value in new[] { _workstationValue, _lineFixedValue, _machineFixedValue,
                     _lastIdValue, _seasonValue, _colorCodeValue, _progressValue })
            UiTextLayout.Attach(value, singleLine: true);
        foreach (var title in new[] { _processTitle, _totalCountTitle, _lastIdTitle, _workstationTitle, _seasonTitle,
                     _lineGroupTitle, _colorCodeTitle, _machineGroupTitle, _progressTitle,
                     _robotTitle, _modelTitle, _sideTitle,
                     _issueTitle, _issueCount, _issueStepStatus })
            title.TextChanged += (_, _) => ScheduleSummaryTitleFit();
        _passButton.Click += OnPassSelected;

        _choiceGroupVisuals["ROBOT"] = new ChoiceGroupVisual(
            _robotBorder, _robotGroup, null, _robotTitle, _robotStatus, _robotChoices);
        _choiceGroupVisuals["MODEL"] = new ChoiceGroupVisual(
            _modelBorder, _modelGroup, null, _modelTitle, _modelStatus, _modelChoices);
        _choiceGroupVisuals["SIZE"] = new ChoiceGroupVisual(
            _sizeBorder, _sizeGroup, _sizeHeading, _sizeTitle, _sizeStatus, _sizeChoices);
        _choiceGroupVisuals["SIDE"] = new ChoiceGroupVisual(
            _sideBorder, _sideGroup, null, _sideTitle, _sideStatus, _sideChoices);
        _issuePanelVisual = new IssuePanelVisual(
            _issueBorder, _issueOuter, _issueHeading, _issueTitle, _issuesFlow);

        var workstations = ResolveConfiguredValues(_settings.Workstations, _settings.WorkstationNumber);
        if (!workstations.Contains(_settings.WorkstationNumber, StringComparer.OrdinalIgnoreCase))
        {
            _settings.WorkstationNumber = workstations[0];
        }

        _fixedLineNumber = ResolveFixedValue(_settings.LineNumber, "1");
        _fixedMachineNumber = ResolveFixedValue(_settings.MachineNumber, "1");
        _settings.LineNumber = _fixedLineNumber;
        _settings.MachineNumber = _fixedMachineNumber;
        _lineFixedValue.Text = _fixedLineNumber;
        _machineFixedValue.Text = _fixedMachineNumber;
        PopulateInspectionOptionButtons();

        UpdateClock();
        PositionCenterBanners();
    }

    private async Task ChangeLanguageAsync(string language)
    {
        if (_languageChangeInProgress || _settingsDialogOpen || _saveInProgress || _modeChangeInProgress || _modelChangeInProgress || _closing) return;
        _languageChangeInProgress = true;
        UpdateUiState();
        try
        {
            // Save only language preference; retain selections and all running communication services.
            var snapshot = CreateSettingsSnapshot();
            snapshot.Language = language;
            var failure = await SaveSettingsSnapshotAsync(snapshot, "LANGUAGE", "LanguageChangeFailed");
            if (failure is not null) return;
            var catalog = UiTextCatalog.Load(_settingsStore.Root);
            await RunOnUiThreadAsync(() =>
            {
                _settings.Language = language;
                _uiLanguage.Language = language;
                _uiLanguage.Catalog = catalog;
                UpdateTeamCallNames();
                UiLocalization.Refresh(this);
                UpdateTagInformation();
                UpdateClock();
                UpdateUiState();
            });
            await LogButtonTouchAsync("LANGUAGE", language.ToUpperInvariant());
            await LogSettingsChangeAsync("Info", "LanguageChanged", $"Language={language}; File={_uiLanguage.Catalog.FilePath}");
            foreach (var notice in _uiLanguage.Catalog.Notices)
                await LogSettingsChangeAsync("Warning", "UiTextConfigurationNotice", notice);
        }
        finally
        {
            await RunOnUiThreadAsync(() =>
            {
                _languageChangeInProgress = false;
                if (!_closing && !IsDisposed) UpdateUiState();
            });
        }
    }

    private void PopulateInspectionOptionButtons()
    {
        PopulateChoiceButtons(
            ResolveConfiguredValues(_settings.Robots, "A"),
            _robotButtons,
            _robotChoices,
            OnRobotSelected,
            "ROBOT",
            useBalancedGrid: false);
        PopulateChoiceButtons(
            ResolveConfiguredValues(_settings.Models, "FREE3.0"),
            _modelButtons,
            _modelChoices,
            OnModelSelected,
            "MODEL",
            useBalancedGrid: false);
        PopulateChoiceButtons(
            ResolveConfiguredValues(_settings.ShoeSizes, "3T"),
            _sizeButtons,
            _sizeChoices,
            OnSizeSelected,
            "SIZE",
            useBalancedGrid: true);
        PopulateChoiceButtons(
            ResolveConfiguredValues(_settings.Sides, "L"),
            _sideButtons,
            _sideChoices,
            OnSideSelected,
            "SIDE",
            useBalancedGrid: false);
    }

    private void ApplyInspectionOptions(InspectionOptions options)
    {
        // Refresh choices immediately, retaining only selections still allowed by the new options.
        options.Validate();
        _settings.InspectionOptions = options;
        _allIssueTypes = options.GetActiveIssueTypes();
        SuspendLayout();
        try
        {
            PopulateInspectionOptionButtons();
            if (_settings.RunMode == RunMode.Auto && _currentTag is { } tag)
            {
                if (!options.TryValidateTag(tag, out var error))
                {
                    RejectRfidTag(tag.RawText, error, alreadyLogged: false);
                    return;
                }
                _selectedRobot = _settings.ResolveRobotDisplayValue(tag.Robot);
                _selectedModel = _settings.ResolveModelDisplayValue(tag.Model);
                _selectedSize = _settings.ResolveSizeDisplayValue(tag.Size);
                _selectedSide = _settings.ResolveSideDisplayValue(tag.Side);
            }
            else if (_settings.RunMode == RunMode.Manual)
            {
                _selectedModel = _settings.FindModelMapping(_settings.ManualProductionModel)?.Display.Trim();
                _selectedRobot = _selectedModel is null ? null : ResolveExistingSelection(_selectedRobot, _robotButtons.Keys);
                _selectedSize = _selectedRobot is null || _selectedModel is null ? null : ResolveExistingSelection(_selectedSize, _sizeButtons.Keys);
                _selectedSide = _selectedSize is null ? null : ResolveExistingSelection(_selectedSide, _sideButtons.Keys);
            }
            RefreshModelIssues();
            _selectedIssueCodes.RemoveWhere(code => !_issueButtons.ContainsKey(code));
            if (!IsInformationReady()) ClearIssues();
            UpdateUiState();
            SetFeedback("INSPECTION OPTIONS SAVED AND APPLIED", Blue);
        }
        finally { ResumeLayout(true); }
    }

    private static string? ResolveExistingSelection(string? selected, IEnumerable<string> choices) =>
        selected is null ? null : choices.FirstOrDefault(value =>
            value.Equals(selected, StringComparison.OrdinalIgnoreCase));

    private async void OnPassSelected(object? sender, EventArgs eventArgs)
    {
        if (_passButton.Tag is not IssueTypeDefinition issue) return;
        var logTask = LogButtonTouchAsync("ISSUE TYPE", issue.Name);
        ToggleIssue(issue);
        await logTask;
    }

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
        // Use the same explicit Display/Protocol lookup as RFID; unknown models get shared choices only.
        var applicable = _settings.InspectionOptions.FilterIssueTypes(_allIssueTypes, _selectedModel);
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

        foreach (var issue in _issueTypes.Where(item => !item.IsPass))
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

        var passIssue = _issueTypes.FirstOrDefault(item => item.IsPass);
        _passButton.Text = passIssue is null ? "PASS" : GetIssueDisplayName(passIssue);
        _passButton.Tag = passIssue;
        UiTextLayout.Attach(_passButton);
        _passButton.Enabled = passIssue is not null;
        if (passIssue is not null)
        {
            _issueButtons[passIssue.Code] = _passButton;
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
            return new Bitmap(image); // Keep a detached copy so the file can be replaced while MIRS is open.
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
        if (issue.IsPass) return localized == english ? english.ToUpperInvariant() : localized;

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

    private void WireEvents()
    {
        _clockTimer.Tick += (_, _) => UpdateClock();
        _healthTimer.Tick += async (_, _) => await UpdateHealthAsync();
        _clockTimer.Start();

        _rfidReader.TagRead += OnTagRead;
        _rfidReader.TagRemoved += OnTagRemoved;
        _rfidReader.StatusChanged += OnRfidStatusChanged;
        if (_rfidReader is IRfidRawDataSource rawSource) rawSource.RawDataReceived += OnRawRfidDataReceived;
        if (_rfidReader is IRfidTagValidationSource validationSource) validationSource.TagRejected += OnRfidTagRejected;
        UiTextLayout.Attach(_rfidRawValue, singleLine: true);

        Shown += async (_, _) =>
        {
            _ = RefreshProductionCountAsync();
            _ = PreloadProductionDashboardAsync();
            try
            {
                _healthTimer.Start();
                if (_settings.OpcUa.Enabled) SetStatus(_opcStatus, "OPC CHECK", Amber);
                await LogSettingsChangeAsync("Info", "ApplicationStarted", "MIRS started.");
                // OPC startup never waits for RFID initialization and never sends a test inspection.
                var health = UpdateHealthAsync();
                await ActivateModeReaderAsync(_settings.RunMode);
                await health;
            }
            catch (OperationCanceledException) when (_lifetime.IsCancellationRequested) { }
            catch (Exception error) { await LogSettingsChangeAsync("Warning", "StartupHealthCheckFailed", ExceptionText.English(error)); }
        };
        FormClosing += OnFormClosing;
    }

    private void OnRobotSelected(string value)
    {
        if (_settings.RunMode != RunMode.Manual || _selectedModel is null || !ProductInputAvailable) return;
        // Changing an earlier product choice clears later choices to prevent inconsistent inspections.
        _selectedRobot = ToggleValue(_selectedRobot, value);
        _selectedSize = null;
        _selectedSide = null;
        ClearIssues();
        UpdateUiState();
    }

    private async void OnModelSelected(string value)
    {
        try { await ApplyManualProductionModelAsync(value); }
        catch (Exception error)
        {
            SetFeedback($"MANUAL MODEL SETTING FAILED - {ExceptionText.English(error)}", Red);
            await LogSettingsChangeAsync("Error", "ManualProductionModelChangeFailed", ExceptionText.English(error));
        }
    }

    private void OnSizeSelected(string value)
    {
        if (_settings.RunMode != RunMode.Manual || _selectedModel is null || _selectedRobot is null || !ProductInputAvailable) return;
        _selectedSize = ToggleValue(_selectedSize, value);
        _selectedSide = null;
        ClearIssues();
        UpdateUiState();
    }

    private void OnSideSelected(string value)
    {
        if (_settings.RunMode != RunMode.Manual || _selectedSize is null || !ProductInputAvailable) return;
        _selectedSide = ToggleValue(_selectedSide, value);
        ClearIssues();
        UpdateUiState();
    }

    private static string? ToggleValue(string? current, string requested) =>
        string.Equals(current, requested, StringComparison.OrdinalIgnoreCase) ? null : requested;

    private void ToggleIssue(IssueTypeDefinition issue)
    {
        if (!ProductInputAvailable) return;
        // Pass and defects are mutually exclusive; no more than three defects can be selected.
        if (!_issueTypes.Contains(issue)) return; // Ignore queued clicks from the previous model's controls.
        if (!IsInformationReady())
        {
            SetFeedback("Complete the product information first.", Amber);
            return;
        }

        if (issue.IsPass)
        {
            _selectedIssueCodes.Clear();
            _selectedIssueCodes.Add(issue.Code);
        }
        else
        {
            foreach (var passCode in _issueTypes.Where(item => item.IsPass).Select(item => item.Code))
            {
                _selectedIssueCodes.Remove(passCode);
            }

            if (!_selectedIssueCodes.Remove(issue.Code))
            {
                if (_selectedIssueCodes.Count >= 3)
                {
                    SetFeedback("A maximum of three issue types can be selected.", Amber);
                    return;
                }

                _selectedIssueCodes.Add(issue.Code);
            }
        }

        UpdateUiState();
    }

    private async Task<SettingsApplyResult> SetModeAsync(RunMode mode)
    {
        // Commit the new mode first; a save failure must leave the current inspection and reader intact.
        if (!Enum.IsDefined(mode)) return new(false, "Invalid operating mode.");
        if (_modeChangeInProgress || _modelChangeInProgress || _saveInProgress || _languageChangeInProgress || _closing)
            return new(false, "The operating mode cannot be changed while another operation is running.");
        if (_settings.RunMode == mode) return new(true, "The operating mode is unchanged.");
        _modeChangeInProgress = true;
        UpdateUiState();
        try
        {
            var snapshot = CreateSettingsSnapshot();
            snapshot.RunMode = mode;
            var failure = await SaveSettingsSnapshotAsync(snapshot, "MODE", "RunModeChangeFailed");
            if (failure is not null) return failure;
            // A failed save must leave the active mode, operator selections and reader untouched.
            _settings.RunMode = mode;
            ClearRfidRejection(closeDialog: true);
            ResetInspection(clearTagFingerprint: true);
            UpdateModeDisplay(mode);
            var result = await ActivateModeReaderAsync(mode);
            await LogSettingsChangeAsync("Info", "RunModeChanged", mode.ToString());
            return result;
        }
        catch (OperationCanceledException) when (_lifetime.IsCancellationRequested)
        {
            return new(false, "Mode change cancelled while MIRS is closing.");
        }
        catch (Exception error)
        {
            SetFeedback($"MODE CHANGE ERROR - {ExceptionText.English(error)}", Red);
            await LogSettingsChangeAsync("Error", "RunModeChangeFailed", ExceptionText.English(error));
            return new(false, "The mode change could not be completed. Check the current mode and settings.");
        }
        finally
        {
            _modeChangeInProgress = false;
            if (!_closing && !IsDisposed) UpdateUiState();
        }
    }

    private async Task<SettingsApplyResult> ActivateModeReaderAsync(RunMode mode)
    {
        UpdateModeDisplay(mode);
        try
        {
            if (mode == RunMode.Auto)
            {
                await _rfidReader.StartAsync(_lifetime.Token);
                SetFeedback("AUTO MODE - Waiting for a DTI513 RFID tag.", Blue);
            }
            else
            {
                await _rfidReader.StopAsync(_lifetime.Token);
                SetFeedback("MANUAL MODE - Select MODEL, ROBOT, SIZE, and SIDE in order.", Navy);
            }
            return new(true, $"{mode} mode applied.");
        }
        catch (OperationCanceledException) when (_lifetime.IsCancellationRequested) { throw; }
        catch (Exception error)
        {
            // Mode persistence is already committed; a reader warning must not restore stale settings.
            SetStatus(_rfidStatus, "RFID", Red);
            SetFeedback($"{mode.ToString().ToUpperInvariant()} MODE SAVED - RFID start/stop failed. Check the reader.", Amber);
            await LogSettingsChangeAsync("Warning", "RunModeReaderFailed", ExceptionText.English(error));
            return new(true, "Mode saved, but RFID start/stop failed. Check the reader.", Warning: true);
        }
    }

    // Persist a detached copy before changing settings observed by readers/publishers.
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
            await RunOnUiThreadAsync(() => SetFeedback($"{section} SETTING FAILED - {ExceptionText.English(error)}", Red));
            await LogSettingsChangeAsync("Error", failureEvent, ExceptionText.English(error));
            return new SettingsApplyResult(false, $"{section} was not saved. {ExceptionText.English(error)}");
        }
    }

    private async Task<SettingsApplyResult> ApplyMainScreenButtonsAsync(bool showEmergencyStop, bool showMaintenanceCall)
    {
        var snapshot = CreateSettingsSnapshot();
        snapshot.ShowEmergencyStopButton = showEmergencyStop;
        snapshot.ShowMaintenanceCallButton = showMaintenanceCall;
        var failure = await SaveSettingsSnapshotAsync(snapshot, "MAIN SCREEN BUTTONS", "MainScreenButtonsChangeFailed");
        if (failure is not null) return failure;
        await RunOnUiThreadAsync(() =>
        {
            _settings.ShowEmergencyStopButton = showEmergencyStop;
            _settings.ShowMaintenanceCallButton = showMaintenanceCall;
            UpdateUiState();
        });
        await LogSettingsChangeAsync("Info", "MainScreenButtonsChanged",
            $"EmergencyStopVisible={showEmergencyStop}, MaintenanceCallVisible={showMaintenanceCall}");
        return new SettingsApplyResult(true, "MAIN SCREEN BUTTONS saved and applied.");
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
        var previous = $"Process={_settings.ProcessName}; Line={_settings.LineNumber}; Machine={_settings.MachineNumber}; WorkstationId={_settings.WorkstationNumber}";
        var snapshot = CreateSettingsSnapshot();
        snapshot.ProcessName = values!.ProcessName;
        snapshot.LineNumber = values.LineNumber;
        snapshot.MachineNumber = values.MachineNumber;
        snapshot.WorkstationNumber = values.WorkstationId;
        snapshot.Workstations = [values.WorkstationId];
        var failure = await SaveSettingsSnapshotAsync(snapshot, "BASIC INFORMATION", "BasicInformationChangeFailed");
        if (failure is not null) return failure;
        await RunOnUiThreadAsync(() =>
        {
            _settings.ProcessName = snapshot.ProcessName;
            _settings.LineNumber = snapshot.LineNumber;
            _settings.MachineNumber = snapshot.MachineNumber;
            _settings.WorkstationNumber = snapshot.WorkstationNumber;
            _settings.Workstations = snapshot.Workstations;
            _fixedLineNumber = snapshot.LineNumber;
            _fixedMachineNumber = snapshot.MachineNumber;
            if (identityChanged)
                ResetInspection(clearTagFingerprint: true, preserveFeedback: true);
            SetFeedback($"BASIC INFORMATION SAVED - LINE {values.LineNumber} | MACHINE {values.MachineNumber} | WORKSTATION ID {values.WorkstationId}", Blue);
            UpdateUiState();
        });
        await LogSettingsChangeAsync("Info", "BasicInformationChanged",
            $"{previous} -> Process={values.ProcessName}; Line={values.LineNumber}; Machine={values.MachineNumber}; WorkstationId={values.WorkstationId}");
        return new SettingsApplyResult(true, "BASIC INFORMATION saved and applied.");
    }

    private async Task<SettingsApplyResult> ApplyManualProductionModelAsync(string value)
    {
        // Persist the main-screen model before changing product choices; the same model never toggles off.
        if (_settings.RunMode != RunMode.Manual)
            return new(false, "Switch to MANUAL mode to change the production model.");
        if (!ProductInputAvailable || _settingsDialogOpen)
            return new(false, "The production model cannot be changed while another operation is running.");
        var model = _settings.FindModelMapping(value);
        if (model is null) return new(false, "Select a valid MANUAL production model.");
        var previous = _settings.ManualProductionModel;
        if (string.Equals(previous, model.Protocol.Trim(), StringComparison.OrdinalIgnoreCase))
            return new(true, "The production model is unchanged.");
        _modelChangeInProgress = true;
        UpdateUiState();
        try
        {
            var snapshot = CreateSettingsSnapshot();
            snapshot.ManualProductionModel = model.Protocol.Trim();
            var failure = await SaveSettingsSnapshotAsync(snapshot, "MANUAL MODEL", "ManualProductionModelChangeFailed");
            if (failure is not null) return failure;
            await RunOnUiThreadAsync(() =>
            {
                _settings.ManualProductionModel = snapshot.ManualProductionModel;
                ResetInspection(clearTagFingerprint: true, preserveFeedback: true);
                SetFeedback($"MANUAL PRODUCTION MODEL SAVED - {model.Display.Trim()}", Blue);
            });
            await LogSettingsChangeAsync("Info", "ManualProductionModelChanged", $"{previous} -> {snapshot.ManualProductionModel}");
            return new(true, "MANUAL production model saved.");
        }
        finally
        {
            _modelChangeInProgress = false;
            if (!_closing && !IsDisposed) UpdateUiState();
        }
    }

    private async Task<SettingsApplyResult> ApplyRfidSettingsAsync(string masterBaseUrl, int port, RfidReadMode readMode)
    {
        // Save before reconnecting; a device warning cannot roll back settings already on disk.
        var previous = $"{_settings.Rfid.MasterBaseUrl}:P{_settings.Rfid.Port}:{_settings.Rfid.ReadMode}";
        var snapshot = CreateSettingsSnapshot();
        snapshot.Rfid.MasterBaseUrl = masterBaseUrl;
        snapshot.Rfid.Port = port;
        snapshot.Rfid.ReadMode = readMode;
        var failure = await SaveSettingsSnapshotAsync(snapshot, "RFID", "RfidSettingsChangeFailed");
        if (failure is not null) return failure;
        _settings.Rfid.MasterBaseUrl = masterBaseUrl;
        _settings.Rfid.Port = port;
        _settings.Rfid.ReadMode = readMode;
        await LogSettingsChangeAsync("Info", "RfidSettingsChanged", $"{previous} -> {masterBaseUrl}:P{port}:{readMode}");
        try
        {
            await _rfidReader.StopAsync(_lifetime.Token);
            if (_settings.RunMode == RunMode.Auto)
            {
                ResetInspection(clearTagFingerprint: true);
                SetFeedback($"RFID CONNECTING - {masterBaseUrl} | P{port} | {readMode.ToString().ToUpperInvariant()}", Blue);
                await _rfidReader.StartAsync(_lifetime.Token);
            }
            else SetFeedback($"RFID SETTINGS SAVED - {masterBaseUrl} | P{port} | {readMode.ToString().ToUpperInvariant()}", Navy);
            UpdateUiState();
            return new SettingsApplyResult(true, _settings.RunMode == RunMode.Auto
                ? "RFID settings saved. Reconnection requested; check the RFID status indicator."
                : "RFID settings saved. They will be used in AUTO mode.");
        }
        catch (Exception error)
        {
            // The file was committed; do not falsely restore an old in-memory configuration.
            await LogSettingsChangeAsync("Warning", "RfidSettingsReconnectFailed", ExceptionText.English(error));
            SetFeedback("RFID SETTINGS SAVED - Reconnection failed. Check the reader connection.", Amber);
            return new SettingsApplyResult(true, "RFID settings saved, but reconnection failed. Check the RFID status and connection.", Warning: true);
        }
    }

    private async Task<SettingsApplyResult> ApplyOpcUaSettingsAsync(
        string endpointUrl, string standbyEndpointUrl, OpcUaAuthenticationMode authenticationMode, string userId, string password, bool enabled)
    {
        var endpointError = OpcUaSettings.ValidateEndpoints(endpointUrl, standbyEndpointUrl);
        if (endpointError is not null) return new SettingsApplyResult(false, endpointError);
        var previous = $"Active={_settings.OpcUa.EndpointUrl}; Standby={_settings.OpcUa.StandbyEndpointUrl}; {_settings.OpcUa.Enabled}:{FormatOpcUaAuthentication(_settings.OpcUa.AuthenticationMode, _settings.OpcUa.UserId)}";
        var passwordChanged = _settings.OpcUa.Password != password;
        var snapshot = CreateSettingsSnapshot();
        snapshot.OpcUa.EndpointUrl = endpointUrl;
        snapshot.OpcUa.StandbyEndpointUrl = standbyEndpointUrl.Trim();
        snapshot.OpcUa.AuthenticationMode = authenticationMode;
        snapshot.OpcUa.UserId = userId;
        snapshot.OpcUa.Password = password;
        snapshot.OpcUa.Enabled = enabled;
        var failure = await SaveSettingsSnapshotAsync(snapshot, "OPC UA", "OpcUaSettingsChangeFailed");
        if (failure is not null) return failure;
        lock (_settings.OpcUa)
        {
            _settings.OpcUa.EndpointUrl = endpointUrl;
            _settings.OpcUa.StandbyEndpointUrl = standbyEndpointUrl.Trim();
            _settings.OpcUa.AuthenticationMode = authenticationMode;
            _settings.OpcUa.UserId = userId;
            _settings.OpcUa.Password = password;
            _settings.OpcUa.Enabled = enabled;
        }
        _outboxSender?.ResetInspectionResult();
        await LogSettingsChangeAsync("Info", "OpcUaSettingsChanged",
            $"{previous} -> Active={endpointUrl}; Standby={standbyEndpointUrl}; {enabled}:{FormatOpcUaAuthentication(authenticationMode, userId)}; password changed={passwordChanged}");
        SetFeedback(enabled ? $"OPC UA SETTINGS SAVED - {endpointUrl}" : $"OPC UA DISABLED - {endpointUrl}", enabled ? Blue : Navy);
        _opcConnectionAttempted = false;
        try
        {
            await Task.WhenAll(_outboxSender?.ResetInspectionConnectionsAsync(_lifetime.Token) ?? Task.CompletedTask,
                _resetAuxiliaryOpcConnections?.Invoke(_lifetime.Token) ?? Task.CompletedTask);
            if (!enabled && _opcPublisher is OpcUaPublisher)
                await _opcPublisher.CheckConnectionAsync(_lifetime.Token);
            await UpdateHealthAsync();
            return new SettingsApplyResult(true, enabled
                ? "OPC UA settings saved. Check the OPC status indicator for connection status."
                : "OPC UA settings saved. Connection DISABLED.");
        }
        catch
        {
            return new SettingsApplyResult(true, "OPC UA settings saved; the connection status could not be refreshed.", Warning: true);
        }
    }

    private static string FormatOpcUaLoginId(string userId) =>
        string.IsNullOrWhiteSpace(userId) ? "NOT_SET" : userId.Trim();

    private static string FormatOpcUaAuthentication(
        OpcUaAuthenticationMode authenticationMode,
        string userId) =>
        authenticationMode == OpcUaAuthenticationMode.Anonymous
            ? "ANONYMOUS"
            : $"ID={FormatOpcUaLoginId(userId)}";

    private void UpdateModeDisplay(RunMode mode)
    {
        _modeDisplay.Text = $"MODE: {mode.ToString().ToUpperInvariant()}";
        _modeDisplay.BackColor = mode == RunMode.Auto ? Blue : Amber;
    }

    private void OnTagRead(object? sender, RfidTagData tag)
    {
        // Reader events arrive in the background; update controls on the UI thread in Auto mode only.
        if (_closing || IsDisposed || Disposing) return;
        if (InvokeRequired)
        {
            BeginInvoke(() => OnTagRead(sender, tag));
            return;
        }

        if (_settings.RunMode != RunMode.Auto)
        {
            return;
        }

        // Also support readers/test adapters that expose only validated TagRead events.
        OnRawRfidDataReceived(sender, tag.RawText);

        if (!RfidTagData.TryParse(tag.RawText, out var parsed, out var error) || parsed is null)
        {
            RejectRfidTag(tag.RawText, error, alreadyLogged: false);
            return;
        }
        tag = parsed;
        if (!_settings.InspectionOptions.TryValidateTag(tag, out error))
        {
            RejectRfidTag(tag.RawText, error, alreadyLogged: false);
            return;
        }
        ClearRfidRejection(closeDialog: true);

        var fingerprint = $"{tag.LastId}|{tag.RawText}";
        if (string.Equals(_lastTagFingerprint, fingerprint, StringComparison.Ordinal))
        {
            return;
        }

        _lastTagFingerprint = fingerprint;
        _currentTag = tag;
        _selectedRobot = _settings.ResolveRobotDisplayValue(tag.Robot);
        _selectedModel = _settings.ResolveModelDisplayValue(tag.Model);
        _selectedSize = _settings.ResolveSizeDisplayValue(tag.Size);
        _selectedSide = _settings.ResolveSideDisplayValue(tag.Side);
        ClearIssues();
        SetFeedback($"RFID OK - Last ID {tag.LastId}", Green);
        _ = _logger.WriteSystemAsync("Info", "RfidRead", tag.RawText, _lifetime.Token);
        UpdateUiState();
    }

    private void OnRawRfidDataReceived(object? sender, string rawText)
    {
        if (_closing || IsDisposed || Disposing) return;
        if (InvokeRequired)
        {
            BeginInvoke(() => OnRawRfidDataReceived(sender, rawText));
            return;
        }
        if (_settings.RunMode != RunMode.Auto || _lastReceivedRfidRawText == rawText) return;
        _lastReceivedRfidRawText = rawText;
        // Escape control characters for a readable single line; keep the received data itself unchanged.
        var display = rawText.Replace("\0", "\\0").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t");
        _rfidRawValue.Text = "RFID RX: {" + display + "}";
        UpdateRfidRawPreview();
        ScheduleSummaryTitleFit();
    }

    private void UpdateRfidRawPreview()
    {
        if (_settings.RunMode != RunMode.Auto) _lastReceivedRfidRawText = null;
        var visible = _lastReceivedRfidRawText is not null;
        if (_rawPreviewLayoutVisible == visible) return;
        _rawPreviewLayoutVisible = visible;
        _rfidRawValue.Visible = visible;
        ScheduleSummaryTitleFit();
    }

    private void OnTagRemoved(object? sender, EventArgs eventArgs)
    {
        if (_closing || IsDisposed || Disposing) return;
        if (InvokeRequired)
        {
            BeginInvoke(() => OnTagRemoved(sender, eventArgs));
            return;
        }

        ClearRfidRejection(closeDialog: true);
        _lastTagFingerprint = null;
        // AUTO product and issue selections belong to the tag currently on the reader.
        // A SAVE already in progress uses its own immutable inspection snapshot.
        if (_settings.RunMode == RunMode.Auto)
        {
            ResetInspection(clearTagFingerprint: true);
        }
    }

    private void OnRfidStatusChanged(object? sender, RfidStatusChangedEventArgs eventArgs)
    {
        if (_closing || IsDisposed || Disposing) return;
        if (InvokeRequired)
        {
            BeginInvoke(() => OnRfidStatusChanged(sender, eventArgs));
            return;
        }

        var color = eventArgs.State switch
        {
            RfidReaderState.Ready => Green,
            RfidReaderState.Connecting => Amber,
            RfidReaderState.Faulted => Red,
            _ => Color.FromArgb(90, 100, 116)
        };
        SetStatus(_rfidStatus, eventArgs.State == RfidReaderState.Off ? "RFID OFF" : "RFID", color);

        if (_settings.RunMode == RunMode.Auto)
        {
            if (eventArgs.State == RfidReaderState.Faulted)
            {
                SetFeedback(eventArgs.Message, Red);
            }
            else if (eventArgs.State == RfidReaderState.Ready && _currentTag is null && _lastRejectedRfidRawText is null)
            {
                SetFeedback("AUTO MODE - Waiting for a DTI513 RFID tag.", Blue);
            }
        }
    }

    private async Task SaveInspectionAsync()
    {
        // Snapshot the selected data once, enqueue locally, then show the one-second completion banner.
        if (!ProductInputAvailable)
        {
            return;
        }

        if (!IsInformationReady() || _selectedIssueCodes.Count == 0)
        {
            SetFeedback("Required information is missing.", Amber);
            return;
        }

        _saveInProgress = true;
        _saveButton.Enabled = false;
        try
        {
            var tag = _currentTag;
            var selectedModel = _settings.RunMode == RunMode.Auto ? tag!.Model : _selectedModel!;
            var selectedSize = _settings.RunMode == RunMode.Auto ? tag!.Size : _selectedSize!;
            var result = new InspectionResult
            {
                Mode = _settings.RunMode,
                WorkstationNumber = _settings.WorkstationNumber,
                LineNumber = _selectedLine!,
                MachineNumber = _selectedMachine!,
                Robot = _settings.RunMode == RunMode.Auto ? tag!.Robot : InspectionProtocol.Robot(_settings.ResolveRobotProtocolValue(_selectedRobot!)),
                Model = _settings.ResolveModelProtocolValue(selectedModel),
                Size = _settings.ResolveSizeProtocolValue(selectedSize),
                Side = _settings.RunMode == RunMode.Auto ? tag!.Side : InspectionProtocol.Side(_settings.ResolveSideProtocolValue(_selectedSide!)),
                // Transmit defects in ascending code order, not in the operator's touch order.
                IssueCodes = _selectedIssueCodes.Order().ToArray(),
                LastId = tag?.LastId ?? NotAvailableValue,
                Season = tag?.Season ?? NotAvailableValue,
                Count = tag?.Count ?? NotAvailableValue,
                ColorCode = tag?.ColorCode ?? NotAvailableValue,
                InDate = tag?.InDate ?? NotAvailableValue,
                OutDate = tag?.OutDate ?? NotAvailableValue,
                RawRfid = tag?.RawText
            };

            var outcome = await _submissionService.SubmitAsync(result, _lifetime.Token);
            if (outcome.Duplicate)
            {
                SetFeedback(outcome.Message, Amber);
                return;
            }
            await RefreshProductionCountAsync();
            await RunOnUiThreadAsync(() => SetFeedback(
                    outcome.Sent
                        ? "SAVED - OPC UA SENT"
                        : "SAVED LOCALLY - AUTOMATIC TRANSMISSION QUEUED",
                    Green));
            await ShowSaveCompletionBannerAsync(_lifetime.Token);
            await RunOnUiThreadAsync(
                () => ResetInspection(clearTagFingerprint: _settings.RunMode == RunMode.Manual));
        }
        catch (OperationCanceledException) when (_lifetime.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            SetFeedback($"SAVE FAILED - {ExceptionText.English(exception)}", Red);
            try { await _logger.WriteSystemAsync("Error", "InspectionSaveFailed", ExceptionText.English(exception)); }
            catch { /* Keep the operator's selection so the inspection can be saved again. */ }
        }
        finally
        {
            await RunOnUiThreadAsync(() =>
            {
                _saveCompletionBanner.Visible = false;
                _saveInProgress = false;
                UpdateUiState();
            });
        }
    }

    private async Task ShowSaveCompletionBannerAsync(CancellationToken cancellationToken)
    {
        await RunOnUiThreadAsync(() =>
        {
            PositionCenterBanners();
            if (string.IsNullOrWhiteSpace(_saveCompletionBanner.Text))
            {
                _saveCompletionBanner.Text = "SAVE COMPLETED";
            }
            _saveCompletionBanner.Visible = true;
            _saveCompletionBanner.BringToFront();
            if (_teamCallNotice.Visible) _teamCallNotice.BringToFront();
        });
        await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
        await RunOnUiThreadAsync(() => _saveCompletionBanner.Visible = false);
    }

    private Task RunOnUiThreadAsync(Action action)
    {
        if (!InvokeRequired)
        {
            action();
            return Task.CompletedTask;
        }

        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        BeginInvoke(() =>
        {
            try
            {
                action();
                completion.TrySetResult();
            }
            catch (Exception exception)
            {
                completion.TrySetException(exception);
            }
        });
        return completion.Task;
    }

    private void PositionCenterBanners()
    {
        const int horizontalMargin = 60;
        var bannerHeight = Math.Clamp(ClientSize.Height / 4, 170, 230);
        var bounds = new Rectangle(
            horizontalMargin,
            Math.Max(0, (ClientSize.Height - bannerHeight) / 2),
            Math.Max(1, ClientSize.Width - (horizontalMargin * 2)),
            bannerHeight);
        _saveCompletionBanner.Bounds = bounds;
        _teamCallNotice.Bounds = bounds;
    }

    private async Task SendTeamCallAsync(int callNumber, TouchButton button)
    {
        if (_closing || _teamCallInProgress || _modeChangeInProgress || !_settings.ShowMaintenanceCallButton) return;

        var team = callNumber == 3 ? "PRODUCTION" : _teamCallNames[callNumber - 1];
        var workstation = _settings.WorkstationNumber;
        var touchLog = LogButtonTouchAsync("ACTION", $"CALL {team}");
        var target = GetMachineCommandTarget();
        if (!_settings.OpcUa.Enabled || target is null || !IsEquipmentNumber(workstation))
        {
            var displayName = button.Subtitle;
            SetFeedback(!_settings.OpcUa.Enabled ? $"{displayName} CALL NOT SENT · OPC OFF" :
                target is null ? $"{displayName} CALL NOT SENT · CHECK LINE / MACHINE" : $"{displayName} CALL NOT SENT · CHECK WORKSTATION ID", Red);
            await touchLog;
            return;
        }

        _teamCallInProgress = true;
        UpdateTeamCallButtons();
        _teamCallNotice.Tag = button;
        _teamCallNotice.Text = $"{button.Subtitle} CALL REQUESTED";
        _teamCallNotice.BackColor = button.SelectedBackColor;
        _teamCallNotice.ForeColor = button.SelectedForeColor;
        PositionCenterBanners();
        _teamCallNotice.Visible = true;
        _teamCallNotice.BringToFront();
        _maintenanceCallTimer.Stop();
        _maintenanceCallTimer.Start();
        try
        {
            PublishResult result;
            try
            {
                result = await _teamCallPublisher.PublishTeamCallAsync(target.Value.Line, target.Value.Machine, workstation,
                    callNumber, _lifetime.Token);
            }
            catch (OperationCanceledException) when (_lifetime.IsCancellationRequested) { return; }
            catch (Exception error) { result = new(false, ExceptionText.English(error)); }

            if (!_closing)
            {
                if (result.PartialSuccess) SetFeedback($"{button.Subtitle} CALL · ONE SERVER CONFIRMED", Amber);
                else if (!result.Success) SetFeedback($"{button.Subtitle} CALL NOT CONFIRMED", Red);
            }
            try
            {
                var outcome = result.PartialSuccess ? "Partial" : result.Success ? "Success" : "Failed";
                await _logger.WriteCommunicationAsync("OPC UA", "TeamCall", outcome,
                    $"Team={team}, Code={callNumber:D2}, Line={target.Value.Line}, Machine={target.Value.Machine}, " +
                    $"WorkstationId={workstation}; {result.Message}", cancellationToken: _lifetime.Token);
            }
            catch { /* A log failure cannot change the result of a call. */ }
        }
        finally
        {
            await touchLog;
            _teamCallInProgress = false;
            if (!_closing) UpdateTeamCallButtons();
        }
    }

    private void UpdateTeamCallNames()
    {
        for (var index = 0; index < _maintenanceCallButtons.Length; index++)
            _maintenanceCallButtons[index].Subtitle = UiLocalization.Text(this, "MainForm.TeamCallName", _teamCallNames[index]);
        if (_teamCallNotice.Visible && _teamCallNotice.Tag is TouchButton lastCall)
            _teamCallNotice.Text = $"{lastCall.Subtitle} CALL REQUESTED";
        ScheduleSummaryTitleFit();
    }

    private void UpdateTeamCallButtons()
    {
        var enabled = !_closing && !_teamCallInProgress && !_modeChangeInProgress &&
            (_settings.RunMode == RunMode.Manual || GetMachineCommandTarget() is not null);
        _maintenanceCallGroup.Enabled = enabled;
        foreach (var button in _maintenanceCallButtons)
        {
            if (button.Selected != enabled) button.Selected = enabled;
        }
    }

    private void ResetInspection(bool clearTagFingerprint, bool preserveFeedback = false)
    {
        // After Auto SAVE, retain the tag fingerprint so the same tag is not immediately reloaded.
        _selectedLine = _fixedLineNumber;
        _selectedMachine = _fixedMachineNumber;
        _selectedRobot = null;
        _selectedModel = _settings.RunMode == RunMode.Manual
            ? _settings.FindModelMapping(_settings.ManualProductionModel)?.Display.Trim() : null;
        _selectedSize = null;
        _selectedSide = null;
        _currentTag = null;
        _selectedIssueCodes.Clear();
        if (clearTagFingerprint)
        {
            _lastTagFingerprint = null;
        }

        if (!preserveFeedback)
        {
            SetFeedback(
                _settings.RunMode == RunMode.Auto
                    ? "AUTO MODE - Waiting for a DTI513 RFID tag."
                    : _selectedModel is null ? "MANUAL MODEL REQUIRED - Select MODEL on the main screen."
                    : "MANUAL MODE - Select MODEL, ROBOT, SIZE, and SIDE in order.",
                _settings.RunMode == RunMode.Auto ? Blue : Navy);
        }
        UpdateUiState();
    }

    private void ClearIssues() => _selectedIssueCodes.Clear();

    private bool ProductInputAvailable => !_saveInProgress && !_loadingStopInProgress && !_modeChangeInProgress &&
        !_modelChangeInProgress && !_languageChangeInProgress && !_closing;

    private (string Line, string Machine)? GetMachineCommandTarget()
    {
        // AUTO requires the actual RFID equipment fields, never the configured fallback used for inspection.
        var line = _settings.RunMode == RunMode.Manual ? _selectedLine : _currentTag?.LineNumber;
        var machine = _settings.RunMode == RunMode.Manual ? _selectedMachine : _currentTag?.MachineNumber;
        return IsEquipmentNumber(line) && IsEquipmentNumber(machine) ? (line!, machine!) : null;
    }

    private static bool IsEquipmentNumber(string? value) =>
        int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number is >= 1 and <= 99;

    private async Task ConfirmAndSendLoadingStopAsync()
    {
        if (!CanSendLoadingStop || Environment.TickCount64 < _loadingStopAvailableAt ||
            _settingsDialogOpen || _emergencyStopDialog is not null || _opcWriteErrorShowing ||
            _rfidErrorDialog is not null || GetMachineCommandTarget() is not { } target) return;

        var workstationId = _settings.WorkstationNumber;
        using var dialog = new EmergencyStopConfirmationForm(target);
        _emergencyStopDialog = dialog;
        UpdateEmergencyStopButton();
        DialogResult confirmation;
        try { confirmation = dialog.ShowDialog(this); }
        finally
        {
            _emergencyStopDialog = null;
            ScheduleRfidError();
        }
        if (confirmation != DialogResult.OK || !CanSendLoadingStop ||
            GetMachineCommandTarget() != target || _settings.WorkstationNumber != workstationId)
        {
            UpdateEmergencyStopButton();
            return;
        }

        _loadingStopAvailableAt = Environment.TickCount64 + LoadingStopCooldownMilliseconds;
        _loadingStopCooldownTimer.Start();
        _loadingStopInProgress = true;
        UpdateUiState();
        SetFeedback("SENDING LOADING STOP REQUEST", Amber);
        try
        {
            PublishResult result;
            try
            {
                result = await _loadingStopPublisher.PublishLoadingStopAsync(target.Line, target.Machine, workstationId, _lifetime.Token);
            }
            catch (OperationCanceledException) when (_lifetime.IsCancellationRequested) { return; }
            catch (Exception error) { result = new(false, ExceptionText.English(error)); }

            if (!_closing)
            {
                if (result.PartialSuccess) SetFeedback("LOADING STOP · ONE SERVER CONFIRMED", Amber);
                else SetFeedback(result.Success ? "LOADING STOP REQUEST SENT" : "LOADING STOP REQUEST NOT CONFIRMED", result.Success ? Green : Red);
            }
            try
            {
                var outcome = result.PartialSuccess ? "Partial" : result.Success ? "Success" : "Failed";
                await _logger.WriteCommunicationAsync("OPC UA", "LoadingStop", outcome,
                    $"Line={target.Line}, Machine={target.Machine}, WorkstationId={workstationId}; {result.Message}",
                    cancellationToken: _lifetime.Token);
            }
            catch { /* A log failure cannot change the outcome of a stop request. */ }
        }
        finally
        {
            _loadingStopInProgress = false;
            if (!_closing) UpdateUiState();
        }
    }

    private bool CanSendLoadingStop => !_closing && !_loadingStopInProgress && !_modeChangeInProgress &&
        _settings.ShowEmergencyStopButton && _settings.OpcUa.Enabled;

    private void UpdateEmergencyStopButton()
    {
        var millisecondsLeft = _loadingStopAvailableAt - Environment.TickCount64;
        if (millisecondsLeft > 0)
            _emergencyStopButton.Text = $"{(millisecondsLeft + 999) / 1000}s";
        else if (_loadingStopCooldownTimer.Enabled)
        {
            _loadingStopCooldownTimer.Stop();
            _emergencyStopButton.Text = LoadingStopCaption;
        }

        _emergencyStopButton.Visible = _settings.ShowEmergencyStopButton;
        var target = CanSendLoadingStop ? GetMachineCommandTarget() : null;
        var enabled = target is not null && millisecondsLeft <= 0 && _emergencyStopDialog is null;
        _emergencyStopButton.Enabled = enabled;
        if (_emergencyStopButton.Selected != enabled) _emergencyStopButton.Selected = enabled;
        // Losing or changing the target invalidates a confirmation already on screen.
        if (_emergencyStopDialog is { Visible: true } dialog && target != dialog.Target)
            dialog.DialogResult = DialogResult.Cancel;
    }

    private bool IsInformationReady() => _settings.RunMode switch
    {
        RunMode.Auto => _currentTag is not null && _settings.InspectionOptions.TryValidateTag(_currentTag, out _),
        _ => _settings.FindModelMapping(_settings.ManualProductionModel) is not null && _selectedRobot is not null &&
             _selectedModel is not null &&
             _selectedSize is not null &&
             _selectedSide is not null
    };

    private void UpdateUiState()
    {
        // Centralize step locking, completion colors and SAVE availability to keep the UI consistent.
        var isManual = _settings.RunMode == RunMode.Manual;
        UpdateRfidRawPreview();
        // AUTO prefers each RFID equipment field; MANUAL and missing RFID fields use station settings.
        var equipmentTag = isManual ? null : _currentTag;
        _selectedLine = ResolveEquipmentValue(equipmentTag?.LineNumber, _fixedLineNumber);
        _selectedMachine = ResolveEquipmentValue(equipmentTag?.MachineNumber, _fixedMachineNumber);
        if (isManual) _selectedModel = _settings.FindModelMapping(_settings.ManualProductionModel)?.Display.Trim();
        var informationReady = IsInformationReady();
        RefreshModelIssues();
        UpdateIssueDisplayNames();
        // Ready inspections always have a result: no selected defects means Pass.
        if (informationReady && _selectedIssueCodes.Count == 0 &&
            _passButton.Tag is IssueTypeDefinition { IsPass: true, IsActive: true } pass)
            _selectedIssueCodes.Add(pass.Code);
        var modeAvailable = ProductInputAvailable;

        SetButtonsEnabled(_robotButtons.Values, modeAvailable && isManual && _selectedModel is not null);
        SetButtonsEnabled(_modelButtons.Values, modeAvailable && isManual);
        SetButtonsEnabled(_sizeButtons.Values, modeAvailable && isManual && _selectedRobot is not null && _selectedModel is not null);
        SetButtonsEnabled(_sideButtons.Values, modeAvailable && isManual && _selectedSize is not null);
        SetButtonsEnabled(_issueButtons.Values, modeAvailable && informationReady);

        var modelState = ResolveProductStepState(isManual, prerequisiteMet: true, _selectedModel is not null);
        var robotState = ResolveProductStepState(isManual, _selectedModel is not null, _selectedRobot is not null);
        var sizeState = ResolveProductStepState(isManual, _selectedRobot is not null && _selectedModel is not null, _selectedSize is not null);
        var sideState = ResolveProductStepState(isManual, _selectedSize is not null, _selectedSide is not null);
        var waiting = !isManual && _currentTag is null
            ? UiLocalization.Text(this, "MainForm.TagWaiting", "WAIT") : null;
        _lineFixedValue.Text = waiting ?? _selectedLine;
        _machineFixedValue.Text = waiting ?? _selectedMachine;
        ApplyChoiceGroupState("ROBOT", robotState);
        ApplyChoiceGroupState("MODEL", modelState);
        ApplyChoiceGroupState("SIZE", sizeState);
        ApplyChoiceGroupState("SIDE", sideState);

        SetButtonsRequired(_robotButtons.Values, robotState == StepVisualState.Current);
        SetButtonsRequired(_modelButtons.Values, modelState == StepVisualState.Current);
        SetButtonsRequired(_sizeButtons.Values, sizeState == StepVisualState.Current);
        SetButtonsRequired(_sideButtons.Values, sideState == StepVisualState.Current);

        var issueState = informationReady
            ? _selectedIssueCodes.Count == 0 ? StepVisualState.Current : StepVisualState.Completed
            : StepVisualState.Locked;
        ApplyIssuePanelState(issueState);
        SetButtonsRequired(_issueButtons.Values, issueState == StepVisualState.Current);

        ApplySelected(_robotButtons, _selectedRobot);
        ApplySelected(_modelButtons, _selectedModel);
        ApplySelected(_sizeButtons, _selectedSize);
        ApplySelected(_sideButtons, _selectedSide);
        foreach (var item in _issueButtons)
        {
            item.Value.Selected = _selectedIssueCodes.Contains(item.Key);
        }

        _processValue.Text = _settings.ProcessName;
        _workstationValue.Text = _settings.WorkstationNumber;
        UpdateTagInformation();
        ApplyWaitingValueStyles();
        _progressValue.Text = $"{CalculateProgress()}/{ProgressTotal}";
        _issueCount.Text = $"SELECTED  {_selectedIssueCodes.Count}/3";

        _settingsButton.Enabled = modeAvailable && !_saveInProgress && !_closing;
        _englishButton.Enabled = _vietnameseButton.Enabled = _settingsButton.Enabled;
        _englishButton.Selected = _uiLanguage.Language == "en";
        _vietnameseButton.Selected = _uiLanguage.Language == "vi";
        UpdateEmergencyStopButton();
        _maintenanceCallGroup.Visible = _settings.ShowMaintenanceCallButton;
        UpdateTeamCallButtons();
        _cancelButton.Enabled = modeAvailable;
        _saveButton.Enabled = modeAvailable && !_saveInProgress && informationReady && _selectedIssueCodes.Count > 0;
        _saveButton.Selected = _saveButton.Enabled;
        ScheduleSummaryTitleFit();
        ScheduleRfidError();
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
                using var valueFont = CreateSummaryValueMinimumFont(pair.Value);
                using var otherFont = CreateSummaryValueMinimumFont(pair.OtherValue);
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
                if (WaitingForTag && _waitingValueStyles.TryGetValue(value, out var style))
                {
                    var size = Math.Min(style.Size, Math.Max(8F, style.Size * 0.8F));
                    using var font = new Font(style.Family, size, style.Style, style.Unit);
                    return TextRenderer.MeasureText(graphics, sample, font, Size.Empty,
                        TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width + ScalePadding(style.Padding, scale / style.Scale).Horizontal + 4;
                }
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
            AlignFooterWithIssuePanel();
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
            var selectionWidth = Math.Max(80F * scale, new[] { _robotTitle, _modelTitle, _sideTitle }
                .Max(label => UiTextLayout.MeasureSingleLine(label).Width + label.Padding.Horizontal + 6));
            foreach (var row in new[] { _robotGroup, _modelGroup, _sideGroup }) SetColumnWidth(row, 0, selectionWidth);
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

    private int CalculateProgress()
    {
        if (_settings.RunMode == RunMode.Auto)
        {
            return _currentTag is null ? 0 : _selectedIssueCodes.Count == 0 ? 4 : 5;
        }

        var progress = 0;
        if (_selectedModel is not null) progress++;
        if (_selectedRobot is not null) progress++;
        if (_selectedSize is not null) progress++;
        if (_selectedSide is not null) progress++;
        if (_selectedIssueCodes.Count > 0) progress++;
        return progress;
    }

    private int ProgressTotal => 5;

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

    private StepVisualState ResolveProductStepState(bool isManual, bool prerequisiteMet, bool completed)
    {
        if (!isManual)
        {
            return _currentTag is null ? StepVisualState.AutoWaiting : StepVisualState.Completed;
        }

        if (completed)
        {
            return StepVisualState.Completed;
        }

        return prerequisiteMet ? StepVisualState.Current : StepVisualState.Locked;
    }

    private void UpdateTagInformation()
    {
        // AUTO tag-only fields wait for RFID; MANUAL has no Last ID, season or color data.
        if (_settings.RunMode == RunMode.Manual)
        {
            _lastIdValue.Text = "NA";
            _seasonValue.Text = "NA";
            _colorCodeValue.Text = "NA";
            return;
        }

        if (_currentTag is null)
        {
            var waiting = UiLocalization.Text(this, "MainForm.TagWaiting", "WAIT");
            _lastIdValue.Text = waiting;
            _seasonValue.Text = waiting;
            _colorCodeValue.Text = waiting;
            return;
        }

        _lastIdValue.Text = DisplayOrNa(_currentTag.LastId);
        _seasonValue.Text = DisplayOrNa(_currentTag.Season);
        _colorCodeValue.Text = DisplayOrNa(_currentTag.ColorCode);
    }

    private static string DisplayOrNa(string? value) =>
        string.IsNullOrWhiteSpace(value) ? "NA" : value.Trim();

    private static string ResolveEquipmentValue(string? tagValue, string configuredValue) =>
        InspectionProtocol.Number(InspectionProtocol.IsUnavailable(tagValue) ? configuredValue : tagValue, "Line/Machine", 2, 99);

    private static string ResolveFixedValue(string? value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();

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
            StepVisualState.AutoWaiting => ("RFID WAIT", Amber),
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

    private async Task UpdateHealthAsync()
    {
        // NET reports reachability, OPC reports a client session, RFID is updated by reader events.
        if (_healthCheckRunning || _closing)
        {
            return;
        }

        _healthCheckRunning = true;
        try
        {
            // An OS network-status error must not prevent a real OPC connection attempt.
            try { SetStatus(_netStatus, "NET", _connectivityProbe.IsNetworkAvailable() ? Green : Red); }
            catch { SetStatus(_netStatus, "NET", Red); }
            if (_settings.OpcUa.Enabled)
            {
                if (!_opcConnectionAttempted)
                {
                    _opcConnectionAttempted = true;
                    SetStatus(_opcStatus, "OPC CHECK", Amber);
                    _opcStatus.AccessibleDescription = "Checking the OPC UA connection. No inspection data is sent.";
                }
                // Healthy sessions are reused without reconnecting; failed checks retry on the existing timer.
                var opcConnection = await _opcPublisher.CheckConnectionAsync(_lifetime.Token);
                if (_closing || IsDisposed) return;
                if (ShowInspectionOpcResult()) return;
                var label = "OPC";
                if (opcConnection.Success && _opcPublisher is OpcUaPublisher publisher)
                    label = string.Equals(publisher.CurrentEndpointUrl, _settings.OpcUa.StandbyEndpointUrl, StringComparison.OrdinalIgnoreCase)
                        ? "OPC STANDBY" : "OPC ACTIVE";
                SetStatus(_opcStatus, label, opcConnection.Success ? Green : Red);
                _opcStatus.AccessibleDescription = opcConnection.Message;
                if (opcConnection.Success) _lastOpcHealthError = null;
            }
            else
            {
                _opcConnectionAttempted = false;
                _lastOpcHealthError = null;
                SetStatus(_opcStatus, "OPC OFF", Color.FromArgb(90, 100, 116));
                _opcStatus.AccessibleDescription = "OPC UA is disabled in SETTINGS.";
            }
        }
        catch (OperationCanceledException) when (_lifetime.IsCancellationRequested)
        {
        }
        catch (Exception error)
        {
            if (_closing || IsDisposed) return;
            if (!ShowInspectionOpcResult())
            {
                SetStatus(_opcStatus, "OPC", Red);
                _opcStatus.AccessibleDescription = "OPC UA connection check failed: " + ExceptionText.English(error);
            }
            if (_lastOpcHealthError != ExceptionText.English(error))
            {
                _lastOpcHealthError = ExceptionText.English(error);
                await LogSettingsChangeAsync("Warning", "OpcConnectionCheckFailed", ExceptionText.English(error));
            }
        }
        finally
        {
            _healthCheckRunning = false;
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
            _settings.RunMode.ToString(),
            group,
            button,
            $"{CalculateProgress()}/{ProgressTotal}",
            _selectedLine ?? string.Empty,
            _selectedMachine ?? string.Empty,
            _selectedRobot ?? string.Empty,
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

    private bool ShowInspectionOpcResult()
    {
        if (!_settings.OpcUa.Enabled || _outboxSender?.LastInspectionResult is not { } result ||
            result.NodeAddressRejected || result.Success && result.ServerRole is null) return false;
        var label = !result.Success ? "OPC" : result.ServerRole == OpcUaServerRole.Active ? "OPC ACTIVE" : "OPC STANDBY";
        SetStatus(_opcStatus, label, result.Success ? Green : Red);
        _opcStatus.AccessibleDescription = result.Success ? "Last inspection Write: " + result.ServerRole
            : "Neither configured OPC UA server confirmed the last inspection Write.";
        return true;
    }

    private void UpdateClock()
    {
        _clockLabel.Text = DateTime.Now.ToString("yyyy-MM-dd\nHH:mm:ss");
        if (IsHandleCreated) _ = RefreshProductionCountAsync();
        if (_outboxSender is null) return;
        ShowInspectionOpcResult();
        var status = _outboxSender.Status;
        var wait = status.NextAttemptAt is { } next
            ? $" ({Math.Max(0, (int)Math.Ceiling((next - DateTimeOffset.UtcNow).TotalSeconds))}s)"
            : string.Empty;
        var storageError = status.State == "STORAGE ERROR";
        var writeErrorCode = storageError ? null : status.WriteErrorCode;
        var stateText = UiLocalization.Text(this, "Outbox.State", status.State);
        var text = $"OPC UA | PENDING {status.Counts.Pending} | {stateText}{wait}";
        if (writeErrorCode is not null)
        {
            // Keep the code compact in the footer. The log retains the name and hexadecimal code.
            var hexStart = writeErrorCode.LastIndexOf("[0x", StringComparison.Ordinal);
            var shortCode = hexStart >= 0 && writeErrorCode.EndsWith(']') ? writeErrorCode[(hexStart + 1)..^1] : writeErrorCode;
            text = $"OPC WRITE ERROR {shortCode} · CHECK LINE/MACHINE";
        }
        // Active errors are red; queued retries are amber.
        var color = storageError || writeErrorCode is not null ? Red
            : status.Counts.Pending > 0 || status.State == "FAILED" ? Amber : Green;
        SetStatus(_outboxStatus, text, Color.White);
        if (_outboxStatus.ForeColor != color) _outboxStatus.ForeColor = color;
        ShowLineMachineWriteWarning();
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

    private async Task PreloadProductionDashboardAsync()
    {
        if (_production is not { } production) return;
        try
        {
            // Warm the daily journal cache after the main window opens. A tap still reads the latest saved data.
            await ReadProductionDashboardAsync(production, DateOnly.FromDateTime(DateTime.Now), _lifetime.Token);
        }
        catch (OperationCanceledException) when (_lifetime.IsCancellationRequested) { }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException)
        {
            // The interactive request reports any read failure if the operator opens the dashboard.
        }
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
        if (_production is not { } production || _productionDashboard is not null || _settingsDialogOpen || _opcWriteErrorShowing ||
            _clickOnceUpdateDialogOpen || _rfidErrorDialog is not null || _emergencyStopDialog is not null || !ProductInputAvailable)
            return;

        var date = DateOnly.FromDateTime(DateTime.Now);
        var equipmentIdentity = $"{_workstationTitle.Text} {_workstationValue.Text}";
        if (_settings.RunMode == RunMode.Manual)
            equipmentIdentity = $"{_lineGroupTitle.Text} {_lineFixedValue.Text}  ·  " +
                $"{_machineGroupTitle.Text} {_machineFixedValue.Text}  ·  {equipmentIdentity}";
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
            ScheduleRfidError();
        }
    }

    private void ShowLineMachineWriteWarning()
    {
        if (_outboxSender is not { HasLineMachineWarning: true } sender || _opcWriteErrorShowing || _clickOnceUpdateDialogOpen ||
            _settingsDialogOpen || _productionDashboard is not null || _rfidErrorDialog is not null || _emergencyStopDialog is not null || !ProductInputAvailable ||
            !IsHandleCreated || !Visible || IsDisposed || Disposing) return;

        // The clock continues inside ShowDialog. Keep one warning open until the operator acknowledges it.
        _opcWriteErrorShowing = true;
        try
        {
            PositionCenterBanners();
            using var dialog = new OpcWriteErrorForm
            {
                ClientSize = _saveCompletionBanner.Size,
                Location = PointToScreen(_saveCompletionBanner.Location)
            };
            UiDialogBounds.KeepOnScreen(dialog, Screen.FromControl(this).WorkingArea);
            if (dialog.ShowDialog(this) == DialogResult.OK) sender.AcknowledgeLineMachineWarning();
        }
        finally
        {
            _opcWriteErrorShowing = false;
            ScheduleRfidError();
        }
    }

    private async void OnFormClosing(object? sender, FormClosingEventArgs eventArgs)
    {
        if (_shutdownComplete) return;

        // Keep the message loop alive until async shutdown has released the reader's gate.
        eventArgs.Cancel = true;
        if (_closing) return;

        _closing = true;
        ClearRfidRejection(closeDialog: true);
        _productionDashboard?.Close();
        _clockTimer.Stop();
        _healthTimer.Stop();
        _maintenanceCallTimer.Stop();
        _loadingStopCooldownTimer.Stop();
        _teamCallNotice.Visible = false;
        UpdateUiState();
        _settingsButton.Enabled = false;
        _cancelButton.Enabled = false;
        try
        {
            // Finish already accepted local saves/mode commits before cancelling their lifetime.
            while (_saveInProgress || _modeChangeInProgress || _modelChangeInProgress || _languageChangeInProgress) await Task.Delay(25);
            await _lifetime.CancelAsync();
            while (_loadingStopInProgress || _teamCallInProgress || _productionCountRefreshing || _productionDashboardLoads > 0)
                await Task.Delay(25);
            _rfidReader.TagRead -= OnTagRead;
            _rfidReader.TagRemoved -= OnTagRemoved;
            _rfidReader.StatusChanged -= OnRfidStatusChanged;
            if (_rfidReader is IRfidRawDataSource rawSource) rawSource.RawDataReceived -= OnRawRfidDataReceived;
            if (_rfidReader is IRfidTagValidationSource validationSource) validationSource.TagRejected -= OnRfidTagRejected;
            try { await _logger.WriteSystemAsync("Info", "ApplicationStopping", "MIRS is stopping communication."); }
            catch { /* A locked log file must not prevent shutdown. */ }
            await _rfidReader.StopAsync(CancellationToken.None);
        }
        catch (Exception error)
        {
            try { await _logger.WriteSystemAsync("Warning", "ApplicationShutdownWarning", ExceptionText.English(error)); }
            catch { /* The final service disposal still runs after the form closes. */ }
        }
        finally
        {
            _shutdownComplete = true;
            // Post a second close instead of re-entering the original FormClosing event.
            if (!IsDisposed && IsHandleCreated) BeginInvoke(new Action(Close));
        }
    }

    private enum StepVisualState
    {
        Locked,
        Current,
        Completed,
        AutoWaiting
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
