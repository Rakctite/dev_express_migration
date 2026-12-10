using VJ_SIPING_INSPECTOR_SYSTEM.Domain;
using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;
using VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

namespace VJ_SIPING_INSPECTOR_SYSTEM;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        ExceptionText.UseEnglishSystemMessages();
        if (WindowsStartupRegistration.TryHandleSetup(args, out var setupExitCode)) return setupExitCode;
        ApplicationConfiguration.Initialize();

        ClickOnceUpdateRequest? approvedUpdate;
        try
        {
            AppPaths.EnsureCreated();
            using var processLock = new FileStream(Path.Combine(AppPaths.Root, "mdrs.lock"),
                FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            var settingsStore = new JsonSettingsStore();
            var settings = settingsStore.LoadSettingsAsync().GetAwaiter().GetResult();
            using var logger = new CsvLogService();

            foreach (var warning in AppPaths.RestoreDefectImages(AppPaths.DefectImages(settingsStore.Root)))
                LogWarning(logger, "DefectImages", warning);
            if (ClickOnceStartupRegistration.IsDeployed)
            {
                foreach (var warning in AppPaths.RestoreOperatingGuides(AppPaths.Manuals))
                    LogWarning(logger, "OperatingGuide", warning);
                try { ClickOnceStartupRegistration.InitializeCurrentUser(); }
                catch (Exception error) { LogWarning(logger, "StartupMigration", ExceptionText.English(error)); }
            }
            foreach (var notice in settingsStore.DefaultFileNotices)
                LogWarning(logger, "DefaultConfigurationNotice", notice);
            foreach (var notice in settingsStore.RecoveryNotices)
                LogWarning(logger, "ConfigurationRecovery", notice);
            if (settingsStore.RecoveryNotices.Count > 0)
                MessageBox.Show(string.Join(Environment.NewLine, settingsStore.RecoveryNotices),
                    "MDRS - Check Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            using var production = new ShiftProductionStore(AppPaths.Root, () => settings.ShiftSchedule);
            foreach (var warning in production.MigrateLegacyReportsAsync().GetAwaiter().GetResult())
                LogWarning(logger, "ProductionCsvMigration", warning);
            var retention = new StorageRetentionService(settings, logger);
            retention.Start();
            try
            {
                using var form = new MainForm(settings, settingsStore, logger, production, SaveDefectAsync,
                    token => MesDefectStore.CheckPortAsync(settings.Mes, token));
                form.EnableClickOnceUpdatePrompt(ClickOnceUpdates.ForCurrentDeployment());
                System.Windows.Forms.Application.Run(form);
                approvedUpdate = form.ApprovedClickOnceUpdate;
            }
            finally
            {
                Task.Run(async () => await retention.DisposeAsync()).GetAwaiter().GetResult();
            }

            async Task SaveDefectAsync(InspectionResult inspection, CancellationToken cancellationToken)
            {
                await MesDefectStore.InsertAsync(settings.Mes, inspection, cancellationToken).ConfigureAwait(false);

                // SQL already accepted the record. A local reporting failure must not prompt another insert.
                try
                {
                    await production.RecordAsync(production.GetPeriod(inspection.CreatedAt), inspection, CancellationToken.None)
                        .ConfigureAwait(false);
                }
                catch (Exception error) { LogWarning(logger, "ProductionRecord", ExceptionText.English(error)); }

                try { await logger.WriteInspectionAsync(inspection, "DB Server saved").ConfigureAwait(false); }
                catch (Exception error) { LogWarning(logger, "InspectionLog", ExceptionText.English(error)); }
            }
        }
        catch (Exception error)
        {
            MessageBox.Show($"MDRS failed to start.\n\n{ExceptionText.English(error)}",
                "MDRS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }

        if (approvedUpdate is null) return 0;
        try { ClickOnceUpdates.Launch(approvedUpdate.DeploymentUrl); }
        catch (Exception)
        {
            MessageBox.Show(approvedUpdate.LaunchFailureText, "MDRS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
        return 0;
    }

    private static void LogWarning(CsvLogService logger, string eventName, string message)
    {
        try { logger.WriteSystemAsync("Warning", eventName, message).GetAwaiter().GetResult(); }
        catch { /* A reporting failure must not prevent defect entry. */ }
    }
}
