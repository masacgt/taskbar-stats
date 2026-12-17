using TaskbarStats.Samplers;
using Xunit;

namespace TaskbarStats.Tests;

public class NetworkRateTests
{
    private static Dictionary<string, NetworkCounters> Counters(params (string Id, long Rx, long Tx)[] pairs)
        => pairs.ToDictionary(pair => pair.Id, pair => new NetworkCounters(pair.Rx, pair.Tx));

    [Fact]
    public void ReorderedAdaptersUsePerIdCountersAndMeasuredElapsedTime()
    {
        var rate = new NetworkRate();
        Assert.Null(rate.Sample(Counters(("A", 0, 0), ("B", 0, 0)), TimeSpan.Zero));
        Assert.Equal(6.0, rate.Sample(Counters(("B", 1_000_000, 0), ("A", 250_000, 250_000)), TimeSpan.FromSeconds(2)));
        Assert.Equal(0, rate.Sample(Counters(("A", 250_000, 250_000), ("B", 1_000_000, 0)), TimeSpan.FromSeconds(3)));
    }

    [Fact]
    public void ResetOnOneAdapterIsNotMaskedByTrafficOnAnother()
    {
        var rate = new NetworkRate();
        Assert.Null(rate.Sample(Counters(("A", 500, 100), ("B", 100, 50)), TimeSpan.Zero));
        Assert.Null(rate.Sample(Counters(("A", 0, 0), ("B", 1000, 150)), TimeSpan.FromSeconds(1)));
        Assert.NotNull(rate.Sample(Counters(("A", 60, 0), ("B", 1100, 150)), TimeSpan.FromSeconds(2)));
    }

    [Fact]
    public void FailureOrDifferentAdapterSetBreaksTheBaseline()
    {
        var rate = new NetworkRate();
        Assert.Null(rate.Sample(Counters(("A", 500, 100)), TimeSpan.Zero));
        Assert.Null(rate.Sample(Counters(("B", 10000, 10000)), TimeSpan.FromSeconds(1)));
        Assert.Null(rate.Sample(null, TimeSpan.FromSeconds(2)));
        Assert.Null(rate.Sample(Counters(("B", 30000, 50000)), TimeSpan.FromSeconds(3)));
        Assert.Null(rate.Sample(Counters(("B", 60000, 80000)), TimeSpan.FromSeconds(10)));
        Assert.NotNull(rate.Sample(Counters(("B", 70000, 90000)), TimeSpan.FromSeconds(11)));
        Assert.Null(rate.Sample(Counters(), TimeSpan.FromSeconds(12)));
    }
}
