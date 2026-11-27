# Desktop Battery

A small Windows tray app that shows your laptop battery state as a colored, symbol-coded icon, with a dashboard for details, diagnostics and history.

![Dashboard, Status tab](assets/screenshots/dashboard-status.png)

*The Status tab. It shows the charge, the power state, and the battery details that Windows reports, including battery health.*

## Features

- Reads the battery from Windows (WMI and ACPI). Works on ThinkPad laptops and on other Windows 10 and 11 laptops.
- A tray icon that changes color and symbol with the battery state.
- A dashboard with three tabs: Status, Diagnostics and History.
- Battery health: full-charge capacity divided by design capacity, as a percent. A value above 120% is unreliable and shows as unavailable. Below 60%, the Diagnostics tab shows "Possible battery degradation" and asks you to check again over several days. The app never tells you to replace the battery.
- Diagnostics: a plain-language finding for the current state, with a next step. It also reports unstable battery communication (3 or more changes between valid and not valid readings within 2 minutes, or a jump of 20 percentage points or more between two readings).
- A 10-minute discharge test. Unplug the charger, press Start, and the app measures the drop in charge and the power draw. Plugging in the charger cancels the test.
- History: the last 720 readings (one hour at 5 seconds each), kept in memory only.
- Report export: Save report writes a `.txt` full report or a `.csv` history.
- Notifications (see below).
- Start with Windows is turned on at the first run, without a dialog. You can turn it off in the tray menu or in Settings.
- Single instance: starting a second copy opens the dashboard of the first one.
- Uninstall from the tray menu.

![Diagnostics tab](assets/screenshots/dashboard-diagnostics.png)

*The Diagnostics tab. It shows what the app found, the next step to take, the 10-minute discharge test and the Save report button.*

![History tab](assets/screenshots/dashboard-history.png)

*The History tab. It lists the latest readings, newest first.*

### Tray icon states

![Tray icon states](assets/screenshots/tray-icons.png)

*All tray icon states. The fill level of the battery follows the charge.*

| Icon | Color | Meaning |
|---|---|---|
| Battery, no symbol | White | Battery detected. Power flags are not known. |
| Battery with lightning bolt | Green | Charging |
| Battery with plug | Blue | AC power connected, not charging (normal when full or at a charge threshold) |
| Battery with down arrow | Orange | Running on battery |
| Battery with "!" | Red | 5% or less and not charging |
| Battery with "?" | Yellow | Battery unavailable (confirmed after 3 failed readings in a row) |
| Last color with "?" | Same as before | One or two readings failed. The app checks again. |

### Notifications

A notification appears as a small toast near the tray. Click it to open the Diagnostics tab. Each kind of notification shows at most once every 5 minutes.

![Notification example](assets/screenshots/notification.png)

*A toast notification: "Charger connected".*

| Event | When it fires | Critical |
|---|---|---|
| Battery not found / not responding | The state becomes unavailable | Yes |
| Battery critically low | The charge falls to 5% or less and the battery is not charging | Yes |
| Battery back | Readings work again after an unavailable state | No |
| Charger connected / Running on battery | The AC power state changes | No |
| Battery readings unstable | Communication becomes unstable | No |

Critical notifications always show. You can turn off the non-critical ones in Settings.

## How it checks the battery

- One read at launch.
- A read on every Windows power event: charger plugged in or unplugged, battery status change, and wake from sleep. This works while the dashboard is closed.
- Live reads every 5 seconds, only while the dashboard is open and not minimized.
- The Refresh button and the tray menu item "Refresh Status" read once at any time.

Each WMI query has a 3-second timeout. A failed query never crashes the app. The result shows as a failed reading.

## Install

1. Download `DesktopBattery.exe` from the [GitHub Releases](../../releases) page.
2. Put it in a permanent folder, for example `%LocalAppData%\Programs\DesktopBattery\`.
3. Run it. No .NET install and no administrator rights are needed.

Windows SmartScreen can warn about the file, because the exe is not code-signed. Click **More info**, then **Run anyway**.

To update, replace the exe and start it. Your settings are kept.

## Use

- Left-click the tray icon to open the dashboard.
- Right-click the tray icon for the menu.
- Closing the dashboard hides it. The app keeps running in the tray. Only Exit and Uninstall stop it.

![Tray menu](assets/screenshots/tray-menu.png)

*The tray menu: Open Battery Dashboard, Refresh Status, Battery Diagnostics, Battery History, Start with Windows (On or Off), Settings, About, Uninstall and Exit.*

## Settings and data

![Settings](assets/screenshots/settings.png)

*Settings: start with Windows, and show or hide non-critical notifications.*

| What | Where |
|---|---|
| Settings | `%AppData%\DesktopBattery\settings.json` |
| Dashboard position | `%AppData%\DesktopBattery\window-position.json` |
| Start with Windows | Registry value `DesktopBattery` in `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` |

The registry value is the only source of truth for Start with Windows. History is never written to disk. Use Save report to keep it.

## Uninstall

Right-click the tray icon and choose **Uninstall**. The app removes the startup entry and the `%AppData%\DesktopBattery` folder, then exits. Delete the exe afterwards.

## Privacy

The app has no network access. No account, no ads. Battery data stays on your PC.

## Limits

- Windows only.
- Battery detection by Windows does not prove that every physical connector is secure.
- The app reads the first battery that Windows reports.

## Build from source

Requirements: the .NET 8 SDK on Windows.

```bash
dotnet build DesktopBattery.sln
dotnet test tests/DesktopBattery.Tests/DesktopBattery.Tests.csproj
dotnet publish src/DesktopBattery/DesktopBattery.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

The single-file executable is `publish/DesktopBattery.exe`.

## License

[MIT](LICENSE)
