using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

internal sealed record ClickOnceUpdateRequest(Uri DeploymentUrl, string LaunchFailureText);

public sealed partial class MainForm
{
    private bool _clickOnceUpdateDialogOpen;

    internal ClickOnceUpdateRequest? ApprovedClickOnceUpdate { get; private set; }

    internal void EnableClickOnceUpdatePrompt(ClickOnceUpdates? updates)
    {
        // Shown fires once per main window, so Later only dismisses this run's reminder.
        if (updates is not null) Shown += async (_, _) => await CheckForClickOnceUpdateAsync(updates);
    }

    private async Task CheckForClickOnceUpdateAsync(ClickOnceUpdates updates)
    {
        try
        {
            var version = await updates.CheckAsync(_lifetime.Token);
            if (version is null) return;

            // Do not cover another operator dialog or interrupt a save already in progress.
            while (!_closing && (!ProductInputAvailable || _settingsDialogOpen || _productionDashboard is not null || _opcWriteErrorShowing ||
                   _rfidErrorDialog is not null || _emergencyStopDialog is not null))
                await Task.Delay(150, _lifetime.Token);
            if (_closing || IsDisposed || Disposing) return;

            using var dialog = new ClickOnceUpdateForm(FormatDisplayVersion(version));
            DialogResult choice;
            _clickOnceUpdateDialogOpen = true;
            try { choice = dialog.ShowDialog(this); }
            finally { _clickOnceUpdateDialogOpen = false; }

            if (_closing) return;
            if (choice == DialogResult.OK)
            {
                ApprovedClickOnceUpdate = new(updates.DeploymentUrl, UiLocalization.Text(this, "Messages.Body",
                    "Could not start the update. Open MIRS again and retry."));
                Close();
            }
            else ScheduleRfidError();
        }
        catch (OperationCanceledException) when (_closing || _lifetime.IsCancellationRequested) { }
        catch (Exception error)
        {
            // An unavailable or invalid deployment manifest does not prevent normal inspection.
            if (!_closing) await LogSettingsChangeAsync("Warning", "ClickOnceUpdateCheckFailed", ExceptionText.English(error));
        }
    }
}
