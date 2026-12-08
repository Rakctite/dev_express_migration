# MIRS Operating Guide

[한국어](MIRS_OPERATING_GUIDE.ko.md)

If MIRS shows **UPDATE AVAILABLE**, choose **UPDATE** to close MIRS and install the new version. Choose **LATER** to keep working and see the reminder the next time you open MIRS.

## Set up the station

- Open **SETTING → BASIC INFORMATION → EDIT** and enter the Workstation ID. For MANUAL, also enter the line and machine numbers. AUTO reads those numbers from the RFID tag.
- At this site, select **MANUAL** for lines 5–7 and **AUTO** for line 8.
- Open **RFID → EDIT** to set the IO Master address, reader port and read mode. **AUTO** uses automatic reads. **COMMAND** sends explicit read commands.
- Open **OPC UA → EDIT** to set the Active and Standby endpoints and authentication. Press **APPLY** in each editor.
- Use **WINDOWS STARTUP** to control launch at Windows sign-in and **MAIN SCREEN BUTTONS** to show or hide **LOADING STOP** and the three maintenance call buttons.

## Inspect and save

1. In **AUTO**, place the tag on the reader. If **RFID TAG ERROR** appears, remove the tag. Removing a tag clears the current selection.
2. In **MANUAL**, select **MODEL → ROBOT → SIZE → SIDE**. The model selection carries over to the next inspection.
3. **PASS** is selected when the product details are complete. Select up to three model-specific issues if needed, then press **SAVE**. In AUTO, a consecutive save with the same Last ID, size and side is blocked.

In **VI**, defect buttons show the English name above the Vietnamese translation when available. **PASS** appears as **Đạt**.

In **SETTING → SHIFT TIMES**, **TOTAL COUNT RESET · ON** (default) shows the current shift's saves in **TOTAL COUNT**. The default starts are 06:00 and 14:00. **TOTAL COUNT RESET · OFF** shows the cumulative total from all saved production records without a timed reset. The count is restored after restarting MIRS. Daily CSV reports continue to use the saved shift times.

Tap the **TOTAL COUNT** label or number to see today's size and defect totals for 06:00–14:00 and 14:00–22:00. Use **TOTAL**, **FREE3.0**, or **FREE5.0** to filter both shifts.

## Station actions and OPC UA

- Use **CALL TPM**, **CALL MODERN**, or **CALL PROD** to request the selected team. The center notice briefly names the team. In AUTO, read a valid RFID tag first. In MANUAL, the call uses the configured line and machine. Check the lower-left status if a call is not confirmed. The station reports STATUS and HEARTBEAT every two seconds.
- **LOADING STOP** blocks new product loading on the selected line and machine. The current job continues. **CONFIRM** sends the request to the configured OPC UA servers and starts a five-second button countdown. A Write acknowledged by only one of two servers is shown as a partial confirmation.
- **SAVE** stores the inspection locally and queues it for both configured servers. One `Good` response completes the queue item. If a request can be retried, it remains Pending.
- For **OPC WRITE ERROR — CHECK LINE / MACHINE**, verify the machine and line information and check the **Communication** log. Press **OK** to close the warning.

## Settings and files

Use **SETTING → OPEN SETTING FOLDER** to open `C:\VJ_SYSTEMS\MIRS\Config`.

| File or folder | Use |
| --- | --- |
| `settings.json` | Station identity, operating mode, connections and shift times |
| `inspection-options.json` | Product options, RFID mappings and issue names. Use **INSPECTION OPTIONS → SAVE FILE** to apply edits. |
| `ui-texts.json` | Screen text. Restart MIRS after editing and use **EN / VI** to select a language. |
| `Config\Defaults` | Factory values used by **RESET DEFAULTS** in the editors |
| `Production\YYYY-MM-DD` | `saves.csv` lists each save and `totals.csv` shows both shift totals. |
| `Logs` | Inspection, communication and operating logs |
