using TaskbarStats.Models;
using TaskbarStats.Samplers;
using TaskbarStats.UI;
using Xunit;

namespace TaskbarStats.Tests;

public class HoverMetricTests
{
    private static readonly DateTime Time = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    private static SystemStatsSample SampleAt(int second) => new() { Timestamp = Time.AddSeconds(second) };

    [Theory]
    [InlineData("CPU", 18, "18%")]
    [InlineData("RAM", 40, "40%")]
    [InlineData("GPU", 64, "64%")]
    [InlineData("VRAM", 50, "50%")]
    [InlineData("Disk1", 10, "10%")]
    [InlineData("Disk3", 79, "79%")]
    [InlineData("LAN", 143.25, "143.25 Mbps")]
    [InlineData("WIFI", 31.5, "31.5 Mbps")]
    public void EveryDisplayedMetricReadsAndFormatsItsOwnValue(string label, double expected, string expectedText)
    {
        using var culture = new CultureScope();
        var sample = SampleAt(0) with
        {
            CpuPercent = 18,
            RamTotalBytes = 20,
            RamAvailableBytes = 12,
            GpuPercent = 64,
            VramTotalBytes = 8,
            VramUsedBytes = 4,
            DiskBusyPercents = new Dictionary<int, double?> { [2] = 79, [0] = 10 },
            LanMbps = 143.25,
            WifiMbps = 31.5,
        };
        var metric = HoverMetric.ForLabel(label)!.Value;
        Assert.Equal(expected, metric.Read(sample));
        Assert.Equal(expectedText, metric.Format(metric.Read(sample)));
    }

    [Theory]
    [InlineData("CPU")]
    [InlineData("RAM")]
    [InlineData("GPU")]
    [InlineData("VRAM")]
    [InlineData("Disk1")]
    [InlineData("LAN")]
    [InlineData("WIFI")]
    public void UnavailableMetricNeverBecomesZero(string label)
    {
        var metric = HoverMetric.ForLabel(label)!.Value;
        var series = HoverSeries.Create(metric, [SampleAt(0)]);
        Assert.Null(series.Latest);
        Assert.Empty(series.Points);
        Assert.Equal("\u2014", metric.Format(series.Latest));
    }

    [Fact]
    public void InvalidValuesAreGapsButIdleZerosAreReal()
    {
        var invalid = SampleAt(0) with
        {
            CpuPercent = double.NaN, GpuPercent = double.PositiveInfinity,
            RamTotalBytes = 100, RamAvailableBytes = 101,
            VramTotalBytes = 100, VramUsedBytes = 101,
            DiskBusyPercents = new Dictionary<int, double?> { [0] = double.NaN },
            LanMbps = -1, WifiMbps = double.PositiveInfinity
        };
        Assert.All(StatsFormatter.BuildLabelOrder([0]), label => Assert.Null(HoverMetric.ForLabel(label)!.Value.Read(invalid)));

        var idle = SampleAt(1) with
        {
            CpuPercent = 0, GpuPercent = 0, RamTotalBytes = 100, RamAvailableBytes = 100,
            VramTotalBytes = 100, VramUsedBytes = 0,
            DiskBusyPercents = new Dictionary<int, double?> { [0] = 0 }, LanMbps = 0, WifiMbps = 0
        };
        Assert.All(StatsFormatter.BuildLabelOrder([0]), label => Assert.Equal(0, HoverMetric.ForLabel(label)!.Value.Read(idle)));
    }

    [Fact]
    public void SeriesClipsTo60SecondsAndNeverConnectsInvalidOrDelayedSamples()
    {
        var metric = HoverMetric.ForLabel("CPU")!.Value;
        var samples = new[]
        {
            SampleAt(-61) with { CpuPercent = 99 },
            SampleAt(-60) with { CpuPercent = 20 },
            SampleAt(-59) with { CpuPercent = 30 },
            SampleAt(-58),
            SampleAt(-57) with { CpuPercent = 40 },
            SampleAt(-1) with { CpuPercent = 55 },
            SampleAt(0) with { CpuPercent = 0 },
        };
        var series = HoverSeries.Create(metric, samples);
        Assert.Equal(new[] { 60d, 59d, 57d, 1d, 0d }, series.Points.Select(point => point.AgeSeconds));
        Assert.Equal(new[] { false, true, false, false, true }, series.Points.Select(point => point.Continues));
        Assert.Equal(0, series.Latest);
        Assert.Equal(100, series.Ceiling);
    }

    [Fact]
    public void GpuChangeDropsPreviousAdaptersButMissingLatestKeepsCurrentAdapterHistory()
    {
        var metric = HoverMetric.ForLabel("GPU")!.Value;
        var series = HoverSeries.Create(metric,
        [
            SampleAt(-2) with { GpuName = "A", GpuVendor = "Vendor", GpuPercent = 80 },
            SampleAt(-1) with { GpuName = "B", GpuVendor = "Vendor", GpuPercent = 25 },
            SampleAt(0)
        ]);
        Assert.Equal(25, Assert.Single(series.Points).Value);
        Assert.Null(series.Latest);
    }

    [Fact]
    public void NetworkScaleIncludesRealPeaksAbove100Percent()
    {
        using var culture = new CultureScope();
        var metric = HoverMetric.ForLabel("LAN")!.Value;
        var series = HoverSeries.Create(metric,
            [SampleAt(-1) with { LanMbps = 10001 }, SampleAt(0) with { LanMbps = 0.001 }]);
        Assert.Equal(20000, series.Ceiling);
        Assert.Equal(10001, series.Points[0].Value);
        Assert.Equal("<0.01 Mbps", metric.Format(series.Latest));
    }

    [Fact]
    public void PhysicalDiskLabelsDoNotShiftWhenAnotherDiskDisappears()
    {
        var disks = DiskAggregator.Aggregate(new (string, double?)[]
        {
            ("3 D:", 83), ("0 C:", 20), ("5 E:", null), ("3 F:", double.NaN),
        });
        Assert.Equal(new[] { "CPU", "RAM", "GPU", "VRAM", "Disk1", "Disk4", "Disk6", "LAN", "WIFI" },
            StatsFormatter.BuildLabelOrder(disks.Keys));
        var sample = SampleAt(-1) with { DiskBusyPercents = disks };
        var sampleAfterRemoval = SampleAt(0) with
        {
            DiskBusyPercents = DiskAggregator.Aggregate(new (string, double?)[] { ("3 D:", 70), ("5 E:", null) }),
        };
        var disk = HoverMetric.ForLabel("Disk4")!.Value;
        Assert.Equal(83, disk.Read(sample));
        Assert.Equal(70, disk.Read(sampleAfterRemoval));
        Assert.Null(HoverMetric.ForLabel("Disk1")!.Value.Read(sampleAfterRemoval));
        Assert.Null(HoverMetric.ForLabel("Disk6")!.Value.Read(sampleAfterRemoval));
        Assert.Null(HoverMetric.ForLabel("Disk0"));
        Assert.Null(HoverMetric.ForLabel("RAMx"));
    }

    private sealed class CultureScope : IDisposable
    {
        private readonly System.Globalization.CultureInfo _old = System.Globalization.CultureInfo.CurrentCulture;
        public CultureScope() => System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        public void Dispose() => System.Globalization.CultureInfo.CurrentCulture = _old;
    }
}
