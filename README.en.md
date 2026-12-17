# TaskbarStats

[日本語](README.md) | [English](README.en.md) | [Português (Brasil)](README.pt-BR.md) | [Español](README.es.md) | [Русский](README.ru.md) | [Français](README.fr.md) | [한국어](README.ko.md) | [简体中文](README.zh-CN.md)

Version 1.3.3

TaskbarStats is a lightweight Windows system monitor that continuously displays CPU, memory, GPU, disk, and network status at the right side of the taskbar.

The display updates every second. Use the tray icon context menu to select displayed metrics, toggle always-on-top behavior, and configure startup launch. No installer is required: run the downloaded EXE or extract the ZIP package.

## Screenshots

v1.3.3 graphs with sample data. Hovering over a taskbar metric opens one graph at a time.

![Example 60-second graphs for CPU, RAM, GPU, VRAM, two disks, LAN, and Wi-Fi](docs/images/taskbarstats-v1.3.3-hover-example.png)

TaskbarStats v1.3.2 with the pointer over CPU: the pop-up shows the last 60 seconds of CPU usage while the taskbar metrics stay visible.

![TaskbarStats v1.3.2: a 60-second CPU usage graph above the taskbar metrics](docs/images/taskbarstats-v1.3.2.png)

Normal display:

![TaskbarStats normal display](docs/images/taskbar-stats.jpg)

Context menu and metric selection:

![TaskbarStats settings menu](docs/images/taskbar-stats-menu.jpg)

## Download

Download the latest version from the [Releases page](https://github.com/masacgt/taskbar-stats/releases).

Choose the ZIP or standalone EXE under Assets. Check the SHA-256 digest against SHA256SUMS.txt when available.

The ZIP package and standalone EXE are self-contained. .NET 8 Runtime does not need to be installed separately.

### First launch

1. Extract the ZIP package to any folder, if you downloaded the ZIP version.
2. Start `TaskbarStats.exe`.
3. The statistics appear at the right side of the taskbar.
4. To exit, right-click the display or tray icon and select **Exit**.

If Windows SmartScreen appears, confirm the publisher and file name before running the app.

## Displayed metrics

- **CPU**: CPU utilization
- **RAM**: Memory utilization
- **GPU**: GPU utilization
- **VRAM**: GPU memory utilization
- **Disk1, Disk2, ...**: Active time for each physical disk
- **LAN**: Wired LAN transfer speed in Mbps. Shows `--` when disconnected.
- **WIFI**: Wi-Fi transfer speed in Mbps. Shows `--` when disconnected.

Right-click the tray icon and open **Display labels** to show or hide each metric. Hiding unused metrics keeps the taskbar display compact.

## Controls

Hover over any visible taskbar metric’s label or value to see its current reading and a line graph of the last 60 seconds. CPU, RAM, GPU, VRAM, and each disk are shown as percentages; LAN and Wi-Fi are shown in Mbps. Missing readings leave gaps in the line. The graph updates every second and closes when you move the pointer away.

Right-click the tray icon or taskbar display to access these actions.

| Action | Description |
|---|---|
| Show history | Opens CPU, RAM, GPU, and VRAM graphs for approximately the last five minutes. Double-clicking also opens the graph. |
| Display labels | Shows or hides CPU, RAM, GPU, VRAM, Disk, LAN, and WIFI. |
| Always on top | Keeps the taskbar display above other windows. |
| Startup | Toggles launch at Windows sign-in. |
| Reset settings | Restores display labels, always-on-top, startup, and history window position and size. |
| Open log folder | Opens the folder containing diagnostic logs. |
| Check for updates | Opens the latest GitHub release page. |
| Exit | Exits the application. |

The tray icon turns yellow at 70% load and red at 90% load.

Display label choices, the **Always on top** setting, and the history window position and size are saved to `%LOCALAPPDATA%\\TaskbarStats\\settings.json` and restored on the next launch. History graph data itself is not saved when the app exits. A startup notification is shown once on the first launch.

## Display language

The user interface is selected automatically from the Windows display language. There is no language menu or per-user language setting.

- Japanese Windows display language (`ja-*`): Japanese
- All other display languages: English

Metric labels such as CPU, RAM, GPU, LAN, and WIFI are shared across both languages.

## GPU support

Radeon uses Windows counters and DXGI for utilization and dedicated memory. On supported drivers, AMD ADL2 can also provide clock and temperature. In the Windows counter path, Radeon takes priority, then the adapter with the most dedicated memory.

CPU, RAM, disk, LAN, and WIFI monitoring continue to work when no supported GPU is detected. GPU and VRAM are shown as `-` or `--`.

## Requirements

- Windows 10 or Windows 11
- x64 PC
- ZIP and standalone EXE packages do not require .NET 8 Runtime
- GPU features depend on the installed GPU and driver

## Troubleshooting

1. Check Task Manager to make sure `TaskbarStats.exe` is not already running. If it is already running, the app shows a duplicate-launch message.
2. If using the ZIP package, extract all files before starting the EXE.
3. Check whether Windows Defender or another security product quarantined the file.
4. If the display does not update, check `%LOCALAPPDATA%\\TaskbarStats\\crash.log`.
5. If the issue persists, open an Issue with the file name, Windows version, and relevant `crash.log` contents.

## Build for developers

The .NET 8 SDK is required.

```bash
dotnet restore
dotnet build TaskbarStats.sln -c Release
dotnet test TaskbarStats.sln -c Release
```

Create a self-contained Windows x64 build:

```bash
dotnet publish TaskbarStats/TaskbarStats.csproj \
  -c Release \
  -r win-x64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  -p:IncludeNativeLibrariesForSelfExtract=true \
  -o dist
```

Create a framework-dependent build:

```bash
dotnet publish TaskbarStats/TaskbarStats.csproj \
  -c Release \
  -r win-x64 \
  --self-contained false \
  -o dist-framework
```

## Project structure

```text
TaskbarStats/
  Program.cs                    Entry point and single-instance management
  Samplers/                     CPU, RAM, GPU, disk, LAN, and WIFI samplers
  UI/                           Tray menu, taskbar display, and history window
  Utils/                        Startup registration and Windows integration
TaskbarStats.Core/              OS-independent calculations and history
TaskbarStats.Tests/             Unit tests for the Core project
```

## License

MIT License


