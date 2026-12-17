using System.Diagnostics;
using System.Net.NetworkInformation;
using TaskbarStats.Utils;

namespace TaskbarStats.Samplers;

/// <summary>Rates for the active Ethernet and Wi-Fi groups, by adapter identity.</summary>
public sealed class NetSampler
{
    private readonly long _start = Stopwatch.GetTimestamp();
    private readonly NetworkRate _lan = new();
    private readonly NetworkRate _wifi = new();
    private bool _errorLogged;

    public (double? LanMbps, double? WifiMbps) Sample()
    {
        TimeSpan time = Stopwatch.GetElapsedTime(_start);
        var lan = new Dictionary<string, NetworkCounters>(StringComparer.Ordinal);
        var wifi = new Dictionary<string, NetworkCounters>(StringComparer.Ordinal);
        bool lanOk = true;
        bool wifiOk = true;
        try
        {
            foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (adapter.OperationalStatus != OperationalStatus.Up) continue;
                switch (adapter.NetworkInterfaceType)
                {
                    case NetworkInterfaceType.Ethernet:
                        lanOk &= TryAddCounters(adapter, lan);
                        break;
                    case NetworkInterfaceType.Wireless80211:
                        wifiOk &= TryAddCounters(adapter, wifi);
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            LogFailure(ex);
            lanOk = wifiOk = false;
        }

        return (_lan.Sample(lanOk ? lan : null, time), _wifi.Sample(wifiOk ? wifi : null, time));
    }

    private bool TryAddCounters(NetworkInterface adapter, Dictionary<string, NetworkCounters> counters)
    {
        try
        {
            if (string.IsNullOrEmpty(adapter.Id)) return false;
            var stats = adapter.GetIPv4Statistics();
            return counters.TryAdd(adapter.Id, new NetworkCounters(stats.BytesReceived, stats.BytesSent));
        }
        catch (Exception ex)
        {
            LogFailure(ex);
            return false;
        }
    }

    private void LogFailure(Exception ex)
    {
        if (_errorLogged) return;
        _errorLogged = true;
        CrashLog.Write("net: sample failed", ex);
    }
}
