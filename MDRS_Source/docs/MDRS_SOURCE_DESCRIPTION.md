# MDRS source and deployment

[한국어](MDRS_SOURCE_DESCRIPTION.ko.md)

`MDRS.sln` builds a .NET 8 Windows Forms app independently of MIRS. Open it in Visual Studio 2022 with the .NET desktop development workload installed.

## Application

`Presentation/MainForm.cs` handles defect selection and displays save results. `Infrastructure` contains the MES connection, SQL persistence, settings, and production summaries. The SQL target is `DEFECTDB.dbo.SIPING_DEFECT`. Application data defaults to `C:\VJ_SYSTEMS\MDRS`. Set `MDRS_ROOT` to override it for testing.

## Publish with ClickOnce

1. Open **Publish** for the **MDRS** project and select the **MDRS-ClickOnce** profile.
2. Set the publish version higher than the deployed version and publish to `dist\MDRS_ClickOnce`.
3. Copy the versioned `Application Files` to the server's `/MDRS/` directory before replacing `MDRS.application`.
4. Open the [deployment manifest](http://192.168.100.5:8003/MDRS/MDRS.application) on a Windows x64 test PC to verify installation and startup.

The profile bundles the .NET 8 runtime. Manifest signing uses the certificate configuration of the publishing environment.
