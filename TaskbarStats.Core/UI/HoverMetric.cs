using TaskbarStats.Models;

namespace TaskbarStats.UI;

public readonly record struct HoverMetric(string Label, bool IsNetwork = false, int DiskNumber = -1)
{
    public static HoverMetric? ForLabel(string label) => label switch
    {
        "CPU" or "RAM" or "GPU" or "VRAM" => new(label),
        StatsFormatter.LanLabel or StatsFormatter.WifiLabel => new(label, IsNetwork: true),
        _ when StatsFormatter.TryGetDiskNumber(label, out int number) => new(label, DiskNumber: number - 1),
        _ => null,
    };

    public double? Read(SystemStatsSample sample)
    {
        double? value = Label switch
        {
            "CPU" => sample.CpuPercent,
            "RAM" when sample.RamTotalBytes > 0 && sample.RamAvailableBytes >= 0
                && sample.RamAvailableBytes <= sample.RamTotalBytes => sample.RamPercent,
            "GPU" => sample.GpuPercent,
            "VRAM" => sample.VramPercent,
            StatsFormatter.LanLabel => sample.LanMbps,
            StatsFormatter.WifiLabel => sample.WifiMbps,
            _ when DiskNumber >= 0 && sample.DiskBusyPercents is { } disks
                && disks.TryGetValue(DiskNumber, out double? busy) => busy,
            _ => null,
        };
        return value is { } n && double.IsFinite(n) && n >= 0 && (IsNetwork || n <= 100) ? n : null;
    }

    public string Format(double? value)
    {
        if (value is not { } n) return "\u2014";
        if (!IsNetwork) return $"{n:0}%";
        if (n > 0 && n < 0.01) return "<0.01 Mbps";
        return n >= 10000 ? $"{n:G4} Mbps" : $"{n:0.##} Mbps";
    }

    public bool MatchesSource(SystemStatsSample previous, SystemStatsSample current) =>
        Label is not ("GPU" or "VRAM")
        || (string.Equals(previous.GpuName, current.GpuName, StringComparison.Ordinal)
            && string.Equals(previous.GpuVendor, current.GpuVendor, StringComparison.Ordinal));
}

public readonly record struct HoverPoint(double AgeSeconds, double Value, bool Continues);

public sealed record HoverSeries(IReadOnlyList<HoverPoint> Points, double? Latest, double Ceiling)
{
    public const int WindowSeconds = 60;
    private const int GapSeconds = 3;

    public static HoverSeries Create(HoverMetric metric, IReadOnlyList<SystemStatsSample> samples)
    {
        if (samples.Count == 0) return new([], null, metric.IsNetwork ? 1 : 100);

        var latest = samples[^1];
        // A failed latest read can omit the adapter name. Retain the last
        // known adapter's history, but leave the current value unavailable.
        var source = (metric.Label is "GPU" or "VRAM") && latest.GpuName is null && latest.GpuVendor is null
            ? samples.LastOrDefault(sample => metric.Read(sample).HasValue) ?? latest
            : latest;
        var points = new List<HoverPoint>();
        SystemStatsSample? previous = null;
        double max = 0;
        foreach (var sample in samples)
        {
            double age = (latest.Timestamp - sample.Timestamp).TotalSeconds;
            if (age < 0 || age > WindowSeconds || !metric.MatchesSource(sample, source)
                || metric.Read(sample) is not double value)
            {
                previous = null;
                continue;
            }

            double elapsed = previous is null ? 0 : (sample.Timestamp - previous.Timestamp).TotalSeconds;
            points.Add(new(age, value, elapsed > 0 && elapsed < GapSeconds));
            previous = sample;
            max = Math.Max(max, value);
        }

        return new(points, metric.Read(latest), metric.IsNetwork ? NetworkCeiling(max) : 100);
    }

    private static double NetworkCeiling(double observed)
    {
        if (observed <= 1) return 1;
        double magnitude = Math.Pow(10, Math.Floor(Math.Log10(observed)));
        double scaled = observed / magnitude;
        double next = (scaled <= 1 ? 1 : scaled <= 2 ? 2 : scaled <= 5 ? 5 : 10) * magnitude;
        return double.IsFinite(next) ? Math.Max(next, observed) : observed;
    }
}
