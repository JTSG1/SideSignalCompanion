# SideSignal privacy guide

[Overview](README.md) · [Setup guide](SETUP.md)

This guide covers SideSignal Companion 0.9.2 for Windows and the separate SideSignal 0.9.2 iCUE widget by tesh.digital.

## What stays on this PC

The companion and widget work locally. They do not send usage analytics to tesh.digital, run an HTTP server or require an SideSignal account or API key. The companion cannot send prompts or approve actions in Codex.

**Try sample chats** uses fictional data. **Use my local Codex activity** opens local Codex databases in read-only mode about every four seconds. The companion reads chat identifiers, status, timestamps, queue membership and read receipts to calculate activity. It does not query message bodies, code, approval logs or credentials.

## What reaches the display

SideSignal was previously named AgentWatch. The data folder keeps its original name so existing iCUE file permissions continue to work. Older and newer versions use the same preferences and summary.

The companion writes a plain-text summary to `%LOCALAPPDATA%\tesh.digital\AgentWatch\status.json`. It contains activity counts, a timestamp and a limited set of chat records with status and times. The widget requests permission to read that file in iCUE. It does not need access to the Codex databases.

Two choices are off by default and work independently.

- **Titles** add up to 72 characters per chat to the summary. A title may contain part of a prompt. Anyone looking at the display may see it.
- **Chat IDs** include identifiers in the summary for tap-to-open links. When you tap a live row, the widget passes the selected ID to iCUE and Windows for the registered Codex link handler. With this option off, the companion still uses identifiers internally to match records across databases.

Preferences are stored in `settings.json` in the same folder. When you open help in the standalone EXE, the app writes its two bundled HTML pages to a `Guides` subfolder there. Other programs with access to these files can read them. Enabling startup adds a shortcut to the current user's Windows Startup folder.

## How to limit or clear activity

- The **eye** button hides titles on the display. To remove titles or IDs from future summaries, disable the corresponding option in the companion and save.
- **Pause and clear** stops activity reads and replaces the current summary with a paused marker.
- **Exit SideSignal** normally writes an offline marker. A crash or failed write can leave the previous summary on disk.
- After exiting, you can delete `status.json` and `settings.json` from the folder above. Uninstalling the companion through Windows removes these files and its startup shortcut. For the standalone version, disable startup before exiting and remove the EXE and the optional `Guides` folder yourself. Your Codex history is separate.

## Downloads and support

GitHub hosts these guides and downloads. GitHub, Windows, iCUE and Codex have their own data practices. [GitHub issues](https://github.com/JTSG1/SideSignalCompanion/issues) are public. For general questions, share only the product versions and a description with personal details removed. Never post your summary, settings, local databases, chat IDs or private titles.
