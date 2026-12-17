# Changelog

## Unreleased

- Hover over any visible taskbar metric to see its last 60 seconds, including GPU, VRAM, each disk, LAN and Wi-Fi. Missing readings are shown as gaps.

## v1.3.2

- Hover over the CPU or RAM label or its value to see current usage and a graph of the last 60 seconds. The graph updates every second and closes when you move away.

## v1.3.1

- Repair a missing TaskbarStats startup target on manual launch and report registration failures.
- Prevent overlapping samples and shutdown races. Improve settings writes and diagnostics.
- Update Radeon utilization and dedicated memory monitoring. Temperature and clock depend on driver support.
- Retry GPU detection after 30 seconds on repeated failures.

## v1.3.0

- Added automatic UI language selection based on the Windows display language: Japanese for `ja-*`, English otherwise.
- Added Japanese and English README links and a complete English README.
- Saved display label and always-on-top settings across restarts.
- Added a one-time startup notification and a friendly duplicate-launch message.
- Added settings reset, log-folder, and latest-release menu actions.
- Saved the history window position and size across restarts.
- Showed `--` for LAN or WIFI when the corresponding adapter is unavailable.

## v1.2.0

- Fixed taskbar labels remaining at `--` when the notification tooltip exceeded the Windows `NotifyIcon.Text` limit.
- Renamed the wired Ethernet metric from `NET` to `LAN`.
- Added a separate `WIFI` metric for active IEEE 802.11 adapters.
- Added LAN and WIFI toggles to the display-label menu.
- Updated the taskbar summary, tooltip, README, and tests for the new labels.
