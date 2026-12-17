namespace TaskbarStats.Samplers;

/// <summary>
/// PDH の \PhysicalDisk インスタンス(ディスク番号 + ボリューム)を
/// ディスク番号ごとに集約し、実際の番号を保持する。
/// </summary>
public static class DiskAggregator
{
    // The disk number is part of the sample, not its index in an array.
    // Keep discovered disks with unreadable counters as null, not zero.
    public static IReadOnlyDictionary<int, double?> Aggregate(IEnumerable<(string Name, double? Value)> items)
    {
        var byDisk = new SortedDictionary<int, double?>();
        foreach ((string name, double? value) in items)
        {
            if (!TryParseDiskNumber(name, out int disk)) continue;
            byDisk.TryGetValue(disk, out double? previous);
            byDisk[disk] = value is { } v && double.IsFinite(v) && v >= 0
                ? Math.Max(previous ?? 0.0, Math.Min(v, 100.0))
                : previous;
        }

        return byDisk;
    }

    /// <summary>
    /// PDH インスタンス名は "0 C:", "10 D:" のような「ディスク番号 + ボリューム」形式。
    /// 先頭の数字列をディスク番号として取り出す。
    /// </summary>
    public static bool TryParseDiskNumber(string instance, out int disk)
    {
        disk = 0;
        int end = 0;
        while (end < instance.Length && char.IsDigit(instance[end]))
        {
            end++;
        }

        if (end == 0)
        {
            return false;
        }

        return int.TryParse(instance.AsSpan(0, end), out disk);
    }
}
