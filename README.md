# AgentWatch Companion

See which local Codex chats are working, queued, unread or finished today on your CORSAIR XENEON EDGE. AgentWatch Companion runs in the Windows notification area and passes a small activity summary to the separate AgentWatch iCUE widget.

**Windows x64 · Free companion · Preview 0.9.0**  
[Download the Windows installer](https://github.com/JTSG1/AgentWatchCompanion/releases/download/v0.9.0-preview/AgentWatch-Companion-x64.msi) · [Release notes and checksum](https://github.com/JTSG1/AgentWatchCompanion/releases/tag/v0.9.0-preview) · [Setup guide](SETUP.md) · [Privacy](PRIVACY.md)

> [!IMPORTANT]
> This preview is unsigned. Windows may show an unknown publisher. If you require a verified publisher, wait for a signed build. The separate AgentWatch widget is required to see the display on the EDGE.

## Start with sample chats

1. Install `AgentWatch-Companion-x64.msi` and open **AgentWatch Companion** from Start.
2. Leave **Try sample chats** selected and choose **Save and run in tray**.
3. Add AgentWatch in iCUE and allow it to read the companion’s `status.json` file. The widget should show **Demo**.

When you are ready for live updates, open **Settings** from the tray icon and choose **Use my local Codex activity**. Chat titles, tap-to-open links and Windows sign-in startup are separate choices. You can leave all three off.

## What you need

- A 64-bit Windows PC with .NET Framework 4.8 and iCUE 5.54 or newer
- A XENEON EDGE and the separately distributed AgentWatch widget
- For live updates, a compatible Codex desktop installation using the default local data folder on the same Windows account

The companion needs no AgentWatch account or API key. It reads local activity metadata and writes a summary about every four seconds. **Pause and clear** stops those reads and replaces the summary with a paused marker.

## Help

Start with [troubleshooting](SETUP.md#troubleshooting). For a reproducible problem, [open an issue](https://github.com/JTSG1/AgentWatchCompanion/issues) with the version numbers and the status you see. Issues are public. Leave out chat titles, chat IDs, local files and screenshots containing personal information.

This repository contains user guides and Windows downloads. GitHub’s automatically generated source archives contain the guides only.

Independent software by **tesh.digital**. Unaffiliated with OpenAI, CORSAIR and Elgato.
