## 日本語

タスクバーのCPUまたはRAMの文字や数値にマウスを重ねると、現在の使用率と直近60秒の折れ線グラフが表示されます。グラフは毎秒更新され、マウスを外すと閉じます。

### v1.3.1から引き継いだ修正

Windows 10 / 11 x64 用です。単体EXEかZIPのどちらかを選んでください。.NET 8 の追加インストールは不要です。

- 自動実行に登録済みのTaskbarStatsが移動・削除された場合、次の手動起動時に登録先を修復します。登録に失敗した場合は通知します。
- 計測処理の重複と終了時の競合を防ぎ、設定保存と診断ログを改善しました。
- Radeonの使用率と専用メモリの取得を見直しました。温度とクロックは対応ドライバーでのみ取得できます。
- GPUの取得に繰り返し失敗した場合は30秒後に再試行します。

更新時は旧版を終了し、新しいEXEを保管先から起動してください。ZIP版は先にすべて展開してください。旧版がまだ存在する場合は、新版のトレイメニューで「自動実行」をONにすると登録先を切り替えられます。

Radeon実機での動作と長時間の安定性は未確認です。問題が続く場合は、発生時刻、GPU名とドライバーのバージョン、個人情報を除いた crash.log の該当部分をお知らせください。

## English

Hover over the CPU or RAM label or its value to see current usage and a graph of the last 60 seconds. The graph updates every second and closes when you move away.

### Also included from v1.3.1

Choose the standalone EXE or ZIP for Windows 10 / 11 x64. Both include the .NET 8 runtime.

- Repair a missing TaskbarStats startup target on manual launch and report registration failures.
- Prevent overlapping samples and shutdown races. Improve settings writes and diagnostics.
- Update Radeon utilization and dedicated memory monitoring. Temperature and clock depend on driver support.
- Retry GPU detection after 30 seconds on repeated failures.

Quit the previous version and run the new EXE from its permanent location. Extract the ZIP first. If the old EXE still exists, turn on Startup in the new tray menu to switch the registered path.

Radeon hardware and long-running stability have not been verified. If issues persist, report the time, GPU and driver version, and relevant crash.log lines with personal information removed.
