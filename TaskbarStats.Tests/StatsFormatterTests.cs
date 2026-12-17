using TaskbarStats.Models;
using TaskbarStats.UI;
using Xunit;

namespace TaskbarStats.Tests;

public class StatsFormatterTests
{
    [Fact]
    public void BuildLabelOrder_InsertsDisksBeforeNet()
    {
        Assert.Equal(
            new[] { "CPU", "RAM", "GPU", "VRAM", "Disk1", "Disk2", "LAN", "WIFI" },
            StatsFormatter.BuildLabelOrder(new[] { 0, 1 }));

        Assert.Equal(
            new[] { "CPU", "RAM", "GPU", "VRAM", "LAN", "WIFI" },
            StatsFormatter.BuildLabelOrder(Array.Empty<int>()));
    }

    [Theory]
    [InlineData("Disk1", true, 1)]
    [InlineData("Disk12", true, 12)]
    [InlineData("Disk0", false, 0)]
    [InlineData("Disk", false, 0)]
    [InlineData("CPU", false, 0)]
    public void TryGetDiskNumber_ParsesDiskLabels(string label, bool expected, int expectedNumber)
    {
        bool actual = StatsFormatter.TryGetDiskNumber(label, out int number);
        Assert.Equal(expected, actual);
        if (expected)
        {
            Assert.Equal(expectedNumber, number);
        }
    }

    [Theory]
    [InlineData(12.4, " 12%")]
    [InlineData(99.6, "100%")]
    [InlineData(0.0, "  0%")]
    [InlineData(null, " --%")]
    public void FormatPercent_PadsToThreeDigits(double? value, string expected)
        => Assert.Equal(expected, StatsFormatter.FormatPercent(value));

    [Theory]
    [InlineData(940.2, " 940")]
    [InlineData(9999.4, "9999")]
    [InlineData(0.4, "   0")]
    [InlineData(null, "  --")]
    public void FormatMbits_PadsToFourDigits(double? value, string expected)
        => Assert.Equal(expected, StatsFormatter.FormatMbits(value));

    [Fact]
    public void BuildSummary_UsesFixedWidthSegments()
    {
        var sample = new SystemStatsSample
        {
            Timestamp = DateTime.Now,
            CpuPercent = 12.4,
            RamTotalBytes = 32L * 1073741824,
            RamAvailableBytes = 16L * 1073741824,
            GpuPercent = 99.6,
            GpuName = "RTX 3090",
            DiskBusyPercents = new Dictionary<int, double?> { [0] = 5.0, [1] = 80.0 },
            LanMbps = 940.2,
            WifiMbps = 120.4,
        };

        string summary = StatsFormatter.BuildSummary(sample, StatsFormatter.BuildLabelOrder(new[] { 0, 1 }));

        Assert.Equal(
            "CPU  12%  RAM  50%  GPU 100%  VRAM  --%  Disk1   5%  Disk2  80%  LAN  940Mbps  WIFI  120Mbps",
            summary);
    }

    [Fact]
    public void BuildSummary_HiddenLabelsAreRemoved()
    {
        var sample = new SystemStatsSample
        {
            Timestamp = DateTime.Now,
            CpuPercent = 1.0,
            RamTotalBytes = 8L * 1073741824,
            RamAvailableBytes = 4L * 1073741824,
            GpuPercent = 10.0,
            LanMbps = 50.0,
            WifiMbps = 25.0,
        };

        string summary = StatsFormatter.BuildSummary(sample, new[] { "CPU", "RAM", "LAN", "WIFI" });

        Assert.Equal("CPU   1%  RAM  50%  LAN   50Mbps  WIFI   25Mbps", summary);
    }

    [Fact]
    public void BuildTooltip_ShowsTempAndClockOnlyWhenGpuVisible()
    {
        var sample = new SystemStatsSample
        {
            Timestamp = DateTime.Now,
            CpuPercent = 10.0,
            RamTotalBytes = 32L * 1073741824,
            RamAvailableBytes = 20L * 1073741824,
            GpuPercent = 50.0,
            GpuName = "RTX 3090",
            GpuTempCelsius = 65,
            GpuClockMHz = 1500,
            LanMbps = 100.0,
            WifiMbps = 50.0,
        };

        string withGpu = StatsFormatter.BuildTooltip(sample, new[] { "CPU", "RAM", "GPU", "VRAM", "LAN", "WIFI" });
        Assert.Contains("GPU   50%  (RTX 3090)", withGpu);
        Assert.Contains("65°C / 1500 MHz", withGpu);
        Assert.Contains("LAN   100Mbps", withGpu);
        Assert.Contains("WIFI  50Mbps", withGpu);

        string withoutGpu = StatsFormatter.BuildTooltip(sample, new[] { "CPU", "RAM", "LAN", "WIFI" });
        Assert.DoesNotContain("65°C", withoutGpu);
        Assert.DoesNotContain("1500 MHz", withoutGpu);
        Assert.Contains("LAN   100Mbps", withoutGpu);
        Assert.Contains("WIFI  50Mbps", withoutGpu);
    }

    [Fact]
    public void BuildTooltip_UndetectedGpuShowsMessage()
    {
        var sample = new SystemStatsSample
        {
            Timestamp = DateTime.Now,
            CpuPercent = 10.0,
            RamTotalBytes = 16L * 1073741824,
            RamAvailableBytes = 8L * 1073741824,
        };

        string tooltip = StatsFormatter.BuildTooltip(sample, new[] { "CPU", "GPU" });

        Assert.Contains("GPU   -   (GPUを検出できません)", tooltip);
    }
}
