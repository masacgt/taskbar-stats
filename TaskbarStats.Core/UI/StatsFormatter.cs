using TaskbarStats.Models;
using TaskbarStats.Samplers;

namespace TaskbarStats.UI;

/// <summary>
/// タスクバー右端ラベル(ストリップ)とトレイのツールチップの
/// 文字列生成。固定幅セグメント + 2 スペース区切り。
/// </summary>
public static class StatsFormatter
{
    public const string LanLabel = "LAN";
    public const string WifiLabel = "WIFI";

    /// <summary>CPU, RAM, GPU, VRAM, physical disks, LAN, WIFI.</summary>
    public static string[] BuildLabelOrder(IEnumerable<int> physicalDiskNumbers)
    {
        var list = new List<string> { "CPU", "RAM", "GPU", "VRAM" };
        foreach (int number in physicalDiskNumbers.Distinct().Order())
        {
            if (number >= 0 && number < int.MaxValue) list.Add($"Disk{number + 1}");
        }

        list.Add(LanLabel);
        list.Add(WifiLabel);
        return list.ToArray();
    }

    /// <summary>3 桁パッドのパーセント (% 付き)。null は " --%"。</summary>
    public static string FormatPercent(double? value)
        => value is { } v ? v.ToString("0").PadLeft(3) + "%" : " --%";

    /// <summary>4 桁パッドの Mbps (最大 9999)。null は "  --"。</summary>
    public static string FormatMbits(double? value)
        => value is { } v ? NetMath.ClampMbps(v).ToString().PadLeft(4) : "  --";

    public static string FormatValue(SystemStatsSample sample, string label)
    {
        HoverMetric? metric = HoverMetric.ForLabel(label);
        double? value = metric?.Read(sample);
        return metric is { IsNetwork: true } ? FormatNetwork(value) : FormatPercent(value);
    }

    public static string FormatSegment(SystemStatsSample sample, string label)
        => $"{label} {FormatValue(sample, label)}";

    public static string BuildSummary(SystemStatsSample sample, string[] visibleLabels)
        => string.Join("  ", visibleLabels.Select(label => FormatSegment(sample, label)));

    public static string BuildTooltip(SystemStatsSample sample, string[] visibleLabels)
    {
        var lines = new List<string>(visibleLabels.Length + 2);
        bool gpuVisible = false;

        foreach (string label in visibleLabels)
        {
            double? metricValue = HoverMetric.ForLabel(label)?.Read(sample);
            switch (label)
            {
                case "CPU":
                    lines.Add(metricValue is { } cpu ? $"CPU   {cpu:F0}%" : "CPU   --%");
                    break;
                case "RAM":
                    lines.Add(metricValue is { } ram
                        ? $"RAM   {ram:F0}%  ({FormatGib(sample.RamUsedBytes)}/{FormatGib(sample.RamTotalBytes)} GB)"
                        : "RAM   --%");
                    break;
                case "GPU":
                    gpuVisible = true;
                    if (metricValue is double gpu)
                    {
                        string name = string.IsNullOrWhiteSpace(sample.GpuName) ? string.Empty : $"  ({sample.GpuName})";
                        lines.Add($"GPU   {gpu:F0}%{name}");
                    }
                    else
                    {
                        lines.Add("GPU   -   (GPUを検出できません)");
                    }

                    break;
                case "VRAM":
                    if (metricValue is double vram)
                    {
                        lines.Add($"VRAM  {vram:F0}%  ({FormatGib(sample.VramUsedBytes ?? 0)}/{FormatGib(sample.VramTotalBytes ?? 0)} GB)");
                    }
                    else
                    {
                        lines.Add("VRAM  -");
                    }

                    break;
                case LanLabel:
                    string lanValue = metricValue is { } lan ? NetMath.ClampMbps(lan).ToString() + "Mbps" : "--";
                    lines.Add($"LAN   {lanValue}");
                    break;
                case WifiLabel:
                    string wifiValue = metricValue is { } wifi ? NetMath.ClampMbps(wifi).ToString() + "Mbps" : "--";
                    lines.Add($"WIFI  {wifiValue}");
                    break;
                default:
                    lines.Add(metricValue is { } disk ? $"{label}  {disk:F0}%" : $"{label}  --%");
                    break;
            }
        }

        if (gpuVisible)
        {
            if (sample.GpuTempCelsius is int temp && sample.GpuClockMHz is int clock)
            {
                lines.Add($"{temp}°C / {clock} MHz");
            }
            else if (sample.GpuTempCelsius is { } temperature)
            {
                lines.Add($"{temperature}°C");
            }
            else if (sample.GpuClockMHz is { } clockOnly)
            {
                lines.Add($"{clockOnly} MHz");
            }
        }

        return string.Join(Environment.NewLine, lines);
    }

    public static string FormatGib(long bytes)
        => bytes > 0 ? (bytes / 1073741824.0).ToString("F1") : "0.0";

    private static string FormatNetwork(double? value)
        => value is { } v ? FormatMbits(v) + "Mbps" : "  --";

    public static bool TryGetDiskNumber(string label, out int number)
    {
        number = 0;
        if (!label.StartsWith("Disk", StringComparison.Ordinal))
        {
            return false;
        }

        return int.TryParse(label["Disk".Length..], out number) && number >= 1;
    }
}
