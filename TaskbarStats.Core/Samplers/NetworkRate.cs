namespace TaskbarStats.Samplers;

public readonly record struct NetworkCounters(long Received, long Sent);

/// <summary>A total rate over the same active adapters and elapsed time.</summary>
public sealed class NetworkRate
{
    private IReadOnlyDictionary<string, NetworkCounters>? _previous;
    private TimeSpan _time;

    public double? Sample(IReadOnlyDictionary<string, NetworkCounters>? current, TimeSpan time)
    {
        var previous = _previous;
        double seconds = (time - _time).TotalSeconds;
        _time = time;
        _previous = current is { Count: > 0 } ? new Dictionary<string, NetworkCounters>(current) : null;
        if (_previous is null || previous is null || _previous.Count != previous.Count
            || seconds <= 0 || seconds >= 3)
        {
            return null;
        }

        double bytes = 0;
        foreach (var (id, now) in _previous)
        {
            if (!previous.TryGetValue(id, out var before)
                || before.Received < 0 || before.Sent < 0
                || now.Received < before.Received || now.Sent < before.Sent)
            {
                return null;
            }

            bytes += (double)(now.Received - before.Received) + (now.Sent - before.Sent);
        }

        return NetMath.BytesPerSecToMbits(bytes / seconds);
    }
}
