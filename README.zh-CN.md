# TaskbarStats

[日本語](README.md) | [English](README.en.md) | [Português (Brasil)](README.pt-BR.md) | [Español](README.es.md) | [Русский](README.ru.md) | [Français](README.fr.md) | [한국어](README.ko.md) | [简体中文](README.zh-CN.md)

版本 1.3.3

TaskbarStats 是一款轻量级 Windows 系统监控工具，在任务栏右侧显示 CPU、内存、GPU、磁盘和网络状态。各项指标每秒更新一次。

## 屏幕截图

v1.3.3 的图表使用示例数据。将鼠标指针移到某个指标上，只会打开该指标的图表。

![CPU、RAM、GPU、VRAM、两块磁盘、LAN 和 Wi-Fi 的 60 秒曲线示例](docs/images/taskbarstats-v1.3.3-hover-example.png)

![TaskbarStats v1.3.2：CPU 使用率曲线显示在任务栏指标上方](docs/images/taskbarstats-v1.3.2.png)

将鼠标指针移到 CPU 指标上，弹出窗口会显示最近 60 秒的 CPU 使用率，任务栏上的指标仍然可见。

## 下载和首次运行

- 系统要求：Windows 10 或 Windows 11，x64 电脑。
- 从[发布页面](https://github.com/masacgt/taskbar-stats/releases)的 **Assets** 区域下载 ZIP 压缩包或独立 EXE。如果提供了 `SHA256SUMS.txt`，可用它核对下载文件的 SHA-256 校验值。
- 如果下载的是 ZIP，请先解压全部文件，再运行 `TaskbarStats.exe`。独立 EXE 可以直接运行。两个版本均无需安装程序，也无需单独安装 .NET 8 Runtime。
- 如果 Windows SmartScreen 显示警告，请在运行前确认文件的来源和名称。

## 使用方法

- 将鼠标指针移到任务栏上任一可见指标的名称或数值上，即可查看当前数值和最近 60 秒的折线图。CPU、RAM、GPU、VRAM 和各块磁盘以百分比显示，LAN 和 Wi-Fi 的速率以 Mbps 显示。缺少测量值的时段会在曲线上留白。图表每秒更新一次，移开指针后关闭。
- 右键单击通知区域图标或任务栏指标，可以选择显示项目、启用置顶、设置登录 Windows 时自动运行或退出应用。通过菜单或双击打开历史记录，可以查看 CPU、RAM、GPU 和 VRAM 最近约五分钟的数据。退出后不会保存历史记录。
- **CPU/RAM/GPU/VRAM** 显示使用率；**Disk1、Disk2…** 显示每块物理磁盘的活动时间；**LAN/WIFI** 显示传输速率（Mbps），未连接时显示 **--**。
- GPU 指标取决于硬件和驱动程序。未检测到受支持的 GPU 时，GPU 和 VRAM 显示 **-** 或 **--**，其他指标仍可使用。

## 应用界面语言

应用根据 Windows 的显示语言自动选择界面语言：`ja-*` 使用日语，其他语言使用英语。本简体中文 README 不会更改应用界面语言。

## 无法启动时

请在任务管理器中确认应用是否已运行，并检查 ZIP 是否完整解压、文件是否被安全软件隔离。如果指标不再更新，请查看 `%LOCALAPPDATA%\TaskbarStats\crash.log`。问题仍存在时，请提交 [Issue](https://github.com/masacgt/taskbar-stats/issues)，附上 Windows 版本、文件名和相关日志片段。

使用 .NET 8 SDK 构建应用的说明见[英文 README](README.en.md#build-for-developers)。

## 许可证

[MIT](LICENSE)
