<img src="companion/SideSignal.svg" alt="" width="78" />

# SideSignal Companion

**AgentWatch is now SideSignal.** Existing widgets and the new companion use the same local status file. [Read the upgrade notes](SETUP.md#upgrading-from-agentwatch) before replacing an older installation.

See which local Codex chats are working, queued, unread or finished today on your CORSAIR XENEON EDGE. SideSignal Companion runs in the Windows notification area and passes a small activity summary to the separate SideSignal iCUE widget.

**Windows x64 · Free companion · Version 0.9.2**  
[Standalone EXE](https://github.com/JTSG1/SideSignalCompanion/releases/download/v0.9.2/SideSignal.exe) · [Windows installer](https://github.com/JTSG1/SideSignalCompanion/releases/download/v0.9.2/SideSignal-Companion-x64.msi) · [Release notes and checksum](https://github.com/JTSG1/SideSignalCompanion/releases/tag/v0.9.2) · [Setup guide](SETUP.md) · [Privacy](PRIVACY.md)

> [!IMPORTANT]
> Both downloads are unsigned. Choose one. The EXE runs directly, while the MSI adds a Start menu entry. Windows may show an unknown publisher. If you require a verified publisher, wait for a signed build. The separate SideSignal widget is required to see the display on the EDGE.

## Start with sample chats

1. Run `SideSignal.exe` from a permanent folder, or install the MSI and open **SideSignal Companion** from Start.
2. Leave **Try sample chats** selected and choose **Save and run in tray**.
3. Add SideSignal in iCUE and allow it to read the companion’s `status.json` file. The widget should show **Demo**.

When you are ready for live updates, open **Settings** from the tray icon and choose **Use my local Codex activity**. Chat titles, tap-to-open links and Windows sign-in startup are separate choices. You can leave all three off.

## What you need

- A 64-bit Windows PC with .NET Framework 4.8 and iCUE 5.54 or newer
- A XENEON EDGE and the separately distributed SideSignal widget
- For live updates, a compatible Codex desktop installation using the default local data folder on the same Windows account

The companion needs no SideSignal account or API key. It reads local activity metadata and writes a summary about every four seconds. **Pause and clear** stops those reads and replaces the summary with a paused marker.

## Help

Start with [troubleshooting](SETUP.md#troubleshooting). For a reproducible problem, [open an issue](https://github.com/JTSG1/SideSignalCompanion/issues) with the version numbers and the status you see. Issues are public. Leave out chat titles, chat IDs, local files and screenshots containing personal information.

## Build the companion

Use 64-bit Windows with PowerShell 7, .NET Framework 4.8 and Node.js 24. The build uses the Windows C# compiler. Node runs the synthetic SQLite tests only.

```powershell
.\Build.ps1 -ExeOnly
```

To also build the MSI, fetch the pinned WiX 3.14.1 package and run the full build.

```powershell
.\tools\Prepare-Wix.ps1
.\Build.ps1
```

The full build checks activity parsing, privacy defaults, embedded guides and the files extracted from the MSI. Outputs and checksums go into `dist`. The tests use generated records. No local Codex installation is needed to build.

This repository covers the Windows companion. The SideSignal iCUE widget is distributed separately.

Independent software by **tesh.digital**. Unaffiliated with OpenAI, CORSAIR and Elgato.
