# MIRS Source Description

[한국어](MIRS_SOURCE_DESCRIPTION.ko.md)

MIRS is a .NET 8 WinForms application. The executable is `MIRS.exe` and the source project is `VJ_SIPING_INSPECTOR_SYSTEM`. The current project version is `1.0.6`. The window caption displays ClickOnce version `1.0.0.6` as `v1.0.6` by omitting a zero third component.

## Open in Visual Studio

Use Visual Studio 2022 with the .NET desktop development workload and the .NET 8 SDK. Open the supplied solution and restore the OPC UA client package (`OPCFoundation.NetStandard.Opc.Ua.Client`) from NuGet.org.

The existing form and message-box calls use the WinForms compatibility code in `Presentation/DevExpressCompatibility.cs`.

## Source map

Paths below are relative to the application project.

| Source | Responsibility |
| --- | --- |
| `Program.cs` | Loads configuration, wires services and coordinates startup and shutdown |
| `Presentation/MainForm*.cs` | WinForms layout, AUTO and MANUAL selection, save feedback and station actions |
| `Presentation/SettingsForm.cs`, `Configuration/` | Settings editors, product options and validation |
| `Infrastructure/Dti513RestRfidReader.cs`, `Domain/RfidTagData.cs`, `Domain/InspectionProtocol.cs` | RFID transport, fixed-width parsing and protocol rules |
| `Application/InspectionSubmissionService.cs`, `Infrastructure/JsonFileOutbox.cs`, `Application/OpcUaOutboxSender.cs` | Durable SAVE, consecutive AUTO duplicate check and inspection delivery |
| `Infrastructure/OpcUaParallelInspectionPublisher.cs`, `Infrastructure/OpcUaPublisher*.cs` | Parallel Active/Standby writes, session management and per-server results |
| `Application/StationStatusReporter.cs` | Station STATUS and HEARTBEAT reporting |
| `Infrastructure/ShiftProductionStore.cs`, `Domain/ProductionDashboard.cs`, `Presentation/ProductionDashboardForm*.cs` | Save records, shift totals, and today's production dashboard |
| `Defaults/`, `Localization/` | Embedded defaults and translation bindings for EN/VI |
| `img/` | Defect PNGs bundled at build time. On startup, MIRS copies only missing images to the operating `img/` folder. |

Forms use `.Designer.cs` files for control layout. Event handlers and operating logic are in the regular form source and its partial classes.

## Data and protocol

- AUTO parses a delimiter-free 48-byte RFID record and validates the product choices against `inspection-options.json`. MANUAL uses the configured line and machine plus the operator’s product selection. SAVE blocks a consecutive AUTO duplicate by Last ID, size and side.
- `OpcUaNodeIdBuilder` and `OpcUaPayloadBuilder` build the inspection Write at `ns=2;s=RS08.MC01.A` for this example. The value is a 16-element String array containing 12 product fields, Workstation ID and up to three issue codes. Underscore padding is removed. PASS is `00`, empty issue slots are `NA`, and MANUAL In/Out times are assigned at the first transmission attempt.
- Each configured server receives the inspection Write. A `Good` response completes the item. With no `Good`, a tag address rejection ends that item after logging and opens an operator acknowledgement popup. Retryable items stay in Pending.
- For Workstation ID `01`, station telemetry writes `ns=2;s=MIRS.W01.STATUS` and `ns=2;s=MIRS.W01.HEARTBEAT` as UInt16 every two seconds. STATUS uses `1` for normal and `3` for an error. HEARTBEAT alternates `0` and `1`.
- Confirming **LOADING STOP** requests a block on new product loading. MIRS writes the two-digit Workstation ID as a scalar String to the machine tag, for example `ns=2;s=RS08.MC01.LOADING_STOP`. Both configured servers receive the request independently. The UI distinguishes full, partial and unconfirmed Writes.
- **CALL TPM**, **CALL MODERN** and **CALL PROD** write the two-digit Workstation ID followed by the team code (`01`, `02`, `03`) to both configured servers. For example, Workstation `01` calling PROD writes `0103` to `ns=2;s=RS08.MC01.CALL_TEAM`.

## Operating data

`Infrastructure/AppPaths.cs` sets the default root to `C:\VJ_SYSTEMS\MIRS`.

The production dashboard groups today's saves by size and model for 06:00–14:00 and 14:00–22:00. It shows total, left and right shoe counts and defect counts. These hours are separate from the configurable **TOTAL COUNT** reset.

| Path | Contents |
| --- | --- |
| `Config/` | Station settings, RFID and issue mappings, EN/VI text and packaged reset defaults |
| `Production/YYYY-MM-DD/` | Save journal in `saves.csv` and shift totals in `totals.csv` |
| `Outbox/`, `Logs/` | Durable delivery queue and audit logs |
| `img/` | Optional defect images named by model protocol and two-digit issue code, such as `FREE30____01.png` |
| `Manuals/` | English and Korean operating guides embedded from `docs/` |
