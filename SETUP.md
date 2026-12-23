# Set up AgentWatch Companion

[Overview](README.md) · [Privacy](PRIVACY.md) · [Windows release](https://github.com/JTSG1/AgentWatchCompanion/releases/tag/v0.9.1)

The Windows companion supplies data to a separate AgentWatch iCUE widget. This guide covers Companion 0.9.1 and widget 0.9.1. They have independent version numbers.

## Install the Windows app

Choose one of the following downloads. The installer and application are unsigned. If you need a verified publisher, wait for a signed build.

- [AgentWatch.exe](https://github.com/JTSG1/AgentWatchCompanion/releases/download/v0.9.1/AgentWatch.exe) runs directly. Place it in a permanent folder before enabling automatic startup. Like the installed version, it saves preferences and activity in your Windows profile.
- [AgentWatch-Companion-x64.msi](https://github.com/JTSG1/AgentWatchCompanion/releases/download/v0.9.1/AgentWatch-Companion-x64.msi) installs for your Windows account. Open **AgentWatch Companion** from **Start**.

Use the same account as Codex and iCUE. Choose **Try sample chats** and **Save and run in tray**. This mode uses fictional activity and leaves your Codex history alone.

To check the download, run this command from the folder containing the download in PowerShell. Replace the filename with `AgentWatch.exe` if you chose the standalone version.

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath '.\AgentWatch-Companion-x64.msi'
```

Compare the result to the matching line in [SHA256SUMS.txt](https://github.com/JTSG1/AgentWatchCompanion/releases/download/v0.9.1/SHA256SUMS.txt). If it differs, do not run the file. A matching checksum identifies the published build but does not verify the publisher.

## Connect the display

1. Install or import the separate AgentWatch widget into iCUE 5.54 or newer. Only the widget package has the `.icuewidget` extension.
2. When iCUE asks for file access, review the single file `<Home>/AppData/Local/tesh.digital/AgentWatch/status.json`. The widget reads this summary for updates.
3. Open **XENEON EDGE → Widgets**. Select an empty slot or create a new page, then select **AgentWatch**. Look for **Demo** and the sample chats.

## Switch to live activity

Open a chat in the Codex desktop app. Right-click the AgentWatch tray icon, choose **Settings**, then select **Use my local Codex activity**. Review these options before selecting **Save and run in tray**.

| Option | What changes |
| --- | --- |
| Include titles | The summary can contain up to 72 characters of each title. Titles can contain prompt text. |
| Include chat IDs | Live rows can ask Windows to open the selected chat in Codex. |
| Start at sign-in | A shortcut starts the app when you sign in to Windows. |

Allow a few seconds for **Live** to appear. With titles off, rows have labels such as **Chat 01**.

## Use the touchscreen

Tap a count to filter the rows. Tap it again or tap **AgentWatch** to return to recent chats. Use the arrows to page through up to 24 chats per view. The eye button hides titles on the screen only.

| Count | Meaning |
| --- | --- |
| Working | The latest turn is in progress. It may be waiting for your reply. |
| Queued | The chat has at least one queued item. A dash means the queue is unavailable. |
| Unread | Codex records an unread turn for the chat. |
| Done today | The latest turn finished successfully since local midnight. |

A chat can appear in more than one count.

## Troubleshooting

| What you see | What to check |
| --- | --- |
| Offline | Run the companion again, save your settings and check the file permission in iCUE. |
| Demo after setup | Select local activity in the companion and save. Check that iCUE can read the summary. |
| No local history | Use the same Windows account for both apps. Check that Codex uses its default data folder and has a chat. |
| Codex format changed | Look for a compatible companion release. Leave the Codex database files unchanged. |
| A tap does nothing | Sample rows have no links. Check that chat IDs are enabled, the widget is at least 0.9.1 and the Codex desktop app handles chat links. The widget cannot confirm that Windows opened a chat. |

## Pause, update or remove

Choose **Pause and clear** in the tray menu to stop activity reads and replace the summary with a paused marker. To resume, choose a data source in **Settings** and save again.

Before an update or removal, choose **Exit AgentWatch**. For the standalone version, first disable automatic startup before exiting. You can then remove the EXE and clear the [local data](PRIVACY.md). For the MSI, use **Windows Settings → Apps → Installed apps → AgentWatch Companion** to uninstall. Remove the widget separately in iCUE. Check your data and startup choices after an upgrade because they may reset.
