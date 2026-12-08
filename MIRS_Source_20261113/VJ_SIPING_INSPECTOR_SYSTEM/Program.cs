using VJ_SIPING_INSPECTOR_SYSTEM.Application;
using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;
using VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

namespace VJ_SIPING_INSPECTOR_SYSTEM;

// Application entry point: load settings, create services, then run the inspection screen.
internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        ExceptionText.UseEnglishSystemMessages();
        // The installer helper changes startup only: no UI, data folders, RFID or OPC UA services.
        if (WindowsStartupRegistration.TryHandleSetup(args, out var setupExitCode)) return setupExitCode;
        ApplicationConfiguration.Initialize();

        ClickOnceUpdateRequest? approvedUpdate = null;
        try
        {
            string? startupCleanupWarning = null;
            // Each returning user retires known pre-upgrade entries without loading other users' hives.
            if (string.Equals(Environment.ProcessPath, WindowsStartupRegistration.InstalledExecutable, StringComparison.OrdinalIgnoreCase))
            {
                try { WindowsStartupRegistration.CleanupLegacyUserStartup(); }
                catch (Exception error) { startupCleanupWarning = ExceptionText.English(error); }
            }
            AppPaths.EnsureCreated();
            var settingsStore = new JsonSettingsStore();
            var settings = settingsStore.LoadSettingsAsync().GetAwaiter().GetResult();
            var issueTypes = settings.InspectionOptions.GetActiveIssueTypes();
            using var logger = new CsvLogService();

            foreach (var warning in AppPaths.RestoreDefectImages(AppPaths.DefectImages(settingsStore.Root)))
            {
                try { logger.WriteSystemAsync("Warning", "DefectImages", warning).GetAwaiter().GetResult(); }
                catch { /* Optional images must not prevent inspection. */ }
            }

            if (ClickOnceStartupRegistration.IsDeployed)
            {
                foreach (var warning in AppPaths.RestoreOperatingGuides(AppPaths.Manuals))
                {
                    try { logger.WriteSystemAsync("Warning", "OperatingGuide", warning).GetAwaiter().GetResult(); }
                    catch { /* An unavailable guide must not prevent inspection. */ }
                }
                try { ClickOnceStartupRegistration.InitializeCurrentUser(); }
                catch (Exception error) { startupCleanupWarning = ExceptionText.English(error); }
            }

            if (startupCleanupWarning is not null)
            {
                try { logger.WriteSystemAsync("Warning", "StartupMigration", startupCleanupWarning).GetAwaiter().GetResult(); }
                catch { /* Startup cleanup must not prevent inspection or hide its original failure. */ }
            }

            WriteConfigurationNotices(settingsStore, logger);
            // Default-file updates are log-only; recovered operating settings require operator review.
            if (settingsStore.RecoveryNotices.Count > 0)
            {
                MessageBox.Show("Configuration recovery notice:\n\n" +
                    string.Join("\n\n", settingsStore.RecoveryNotices) +
                    "\n\nReview SETTINGS before starting inspection.", "MIRS - Check Settings",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            using var production = new ShiftProductionStore(AppPaths.Root, () => settings.ShiftSchedule);
            using var outbox = new JsonFileOutbox(production: production);
            using var opcPublisher = new OpcUaPublisher(settings.OpcUa, logger);
            using var inspectionPublisher = new OpcUaParallelInspectionPublisher(settings.OpcUa, opcPublisher);
            using var stationPublisher = new OpcUaParallelInspectionPublisher(settings.OpcUa, opcPublisher);
            using var loadingStopPublisher = new OpcUaParallelInspectionPublisher(settings.OpcUa, opcPublisher);
            using var teamCallPublisher = new OpcUaParallelInspectionPublisher(settings.OpcUa, opcPublisher);
            var submissionService = new InspectionSubmissionService(outbox, logger);
            var sender = new OpcUaOutboxSender(outbox, inspectionPublisher, logger, settings.OpcUa);
            var rfidReader = new Dti513RestRfidReader(settings.Rfid, logger: logger);
            var connectivityProbe = new ConnectivityProbe();
            var stationStatus = new StationStatusReporter(settings, rfidReader, stationPublisher, connectivityProbe.IsNetworkAvailable, logger);
            var retention = new StorageRetentionService(settings, logger);

            try
            {
                sender.StartAsync().GetAwaiter().GetResult();
                foreach (var warning in production.MigrateLegacyReportsAsync().GetAwaiter().GetResult())
                {
                    try { logger.WriteSystemAsync("Warning", "ProductionCsvMigration", warning).GetAwaiter().GetResult(); }
                    catch { /* Log availability must not prevent inspection. */ }
                }
                // The sender owns the data-root process lock before background maintenance starts.
                retention.Start();
                stationStatus.StartAsync().GetAwaiter().GetResult();
                using var form = new MainForm(
                    settings,
                    issueTypes,
                    settingsStore,
                    logger,
                    submissionService,
                    opcPublisher,
                    rfidReader,
                    connectivityProbe,
                    sender,
                    production: production,
                    resetAuxiliaryOpcConnections: token => Task.WhenAll(
                        stationPublisher.ResetConnectionsAsync(token), loadingStopPublisher.ResetConnectionsAsync(token),
                        teamCallPublisher.ResetConnectionsAsync(token)),
                    loadingStopPublisher: loadingStopPublisher,
                    teamCallPublisher: teamCallPublisher);
                form.EnableClickOnceUpdatePrompt(ClickOnceUpdates.ForCurrentDeployment());
                System.Windows.Forms.Application.Run(form);
                approvedUpdate = form.ApprovedClickOnceUpdate;
            }
            finally
            {
                // The UI loop is gone: dispose services without capturing its synchronization context.
                Task.Run(() => StopServicesAsync(stationStatus, retention, sender, rfidReader, logger)).GetAwaiter().GetResult();
            }
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"MIRS failed to start.\n\n{ExceptionText.English(exception)}",
                "MIRS",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return 1;
        }
        if (approvedUpdate is not null)
        {
            // The next ClickOnce process must start after the old one has released the outbox and device connections.
            try { ClickOnceUpdates.Launch(approvedUpdate.DeploymentUrl); }
            catch (Exception)
            {
                MessageBox.Show(approvedUpdate.LaunchFailureText, "MIRS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
        }
        return 0;
    }

    private static async Task StopServicesAsync(StationStatusReporter stationStatus, StorageRetentionService retention, OpcUaOutboxSender sender,
        Dti513RestRfidReader rfidReader, CsvLogService logger)
    {
        // Always release every service before its shared logger/outbox goes out of scope.
        try { await stationStatus.DisposeAsync().ConfigureAwait(false); }
        finally
        {
            try { await retention.DisposeAsync().ConfigureAwait(false); }
            finally
            {
                try { await sender.DisposeAsync().ConfigureAwait(false); }
                finally { await rfidReader.DisposeAsync().ConfigureAwait(false); }
            }
        }
        try { await logger.WriteSystemAsync("Info", "ApplicationStopped", "MIRS stopped.").ConfigureAwait(false); }
        catch { /* Shutdown must succeed even when an operator has the CSV open. */ }
    }

    private static void WriteConfigurationNotices(JsonSettingsStore settingsStore, CsvLogService logger)
    {
        var notices = settingsStore.DefaultFileNotices
            .Select(message => (Event: "DefaultConfigurationNotice", Message: message))
            .Concat(settingsStore.RecoveryNotices
                .Select(message => (Event: "ConfigurationRecovery", Message: message)));
        foreach (var notice in notices)
        {
            try { logger.WriteSystemAsync("Warning", notice.Event, notice.Message).GetAwaiter().GetResult(); }
            catch { /* File/log failures must not prevent access to settings. */ }
        }
    }
}
