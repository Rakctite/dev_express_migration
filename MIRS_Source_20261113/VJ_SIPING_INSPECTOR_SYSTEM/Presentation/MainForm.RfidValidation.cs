using System.Text.Json;
using VJ_SIPING_INSPECTOR_SYSTEM.Application;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

public sealed partial class MainForm
{
    private string? _lastRejectedRfidRawText;
    private string? _lastRejectedRfidReason;
    private bool _rfidErrorPending;
    private bool _rfidErrorScheduled;
    private RfidErrorForm? _rfidErrorDialog;

    private void OnRfidTagRejected(object? sender, RfidTagRejectedEventArgs rejection)
    {
        if (_closing || IsDisposed || Disposing) return;
        if (InvokeRequired)
        {
            BeginInvoke(() => OnRfidTagRejected(sender, rejection));
            return;
        }
        if (_settings.RunMode != RunMode.Auto) return;
        OnRawRfidDataReceived(sender, rejection.RawText);
        // The reader already records protocol failures with retry counts and minute summaries.
        RejectRfidTag(rejection.RawText, rejection.Reason, alreadyLogged: true);
    }

    private void RejectRfidTag(string rawText, string reason, bool alreadyLogged)
    {
        if (_closing || _settings.RunMode != RunMode.Auto) return;
        if (_lastRejectedRfidRawText == rawText && _lastRejectedRfidReason == reason) return;
        _lastRejectedRfidRawText = rawText;
        _lastRejectedRfidReason = reason;
        // Discard previous product choices so an invalid replacement can never save the last good tag.
        ResetInspection(clearTagFingerprint: true, preserveFeedback: true);
        SetFeedback($"RFID TAG ERROR - {reason}", Red);
        if (!alreadyLogged) _ = LogRfidRejectionAsync(rawText, reason);
        // Do not queue another popup for bad data received while the current one is still visible.
        _rfidErrorPending = _rfidErrorDialog is null;
        ScheduleRfidError();
    }

    private async Task LogRfidRejectionAsync(string rawText, string reason)
    {
        try
        {
            await _logger.WriteCommunicationAsync("RFID", "TagValidation", "Failed",
                $"Scope=ConfiguredOptions, RawText={JsonSerializer.Serialize(rawText)}, Reason={reason}", _lifetime.Token);
        }
        catch { /* Logging must not prevent rejection or block the operator popup. */ }
    }

    private bool CanShowRfidError() => _rfidErrorPending && _rfidErrorDialog is null &&
        !_closing && !IsDisposed && !Disposing && IsHandleCreated && Visible &&
        !_settingsDialogOpen && _productionDashboard is null && !_opcWriteErrorShowing && !_clickOnceUpdateDialogOpen &&
        _emergencyStopDialog is null && ProductInputAvailable &&
        _settings.RunMode == RunMode.Auto;

    private void ScheduleRfidError()
    {
        if (_rfidErrorScheduled || !CanShowRfidError()) return;
        _rfidErrorScheduled = true;
        BeginInvoke(new Action(() =>
        {
            _rfidErrorScheduled = false;
            if (!CanShowRfidError()) return;
            _rfidErrorPending = false;
            using var dialog = new RfidErrorForm();
            _rfidErrorDialog = dialog;
            try { dialog.ShowDialog(this); }
            finally { _rfidErrorDialog = null; }
        }));
    }

    private void ClearRfidRejection(bool closeDialog)
    {
        _lastRejectedRfidRawText = null;
        _lastRejectedRfidReason = null;
        _rfidErrorPending = false;
        // Removal or a valid replacement closes the popup while its modal message loop is running.
        if (closeDialog && _rfidErrorDialog is { IsDisposed: false } dialog)
        {
            dialog.DialogResult = DialogResult.Cancel;
            dialog.Close();
        }
    }
}
