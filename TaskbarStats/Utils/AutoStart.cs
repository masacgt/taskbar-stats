using Microsoft.Win32;

namespace TaskbarStats.Utils;

public static class AutoStart
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "TaskbarStats";

    public static string ExePath =>
        Environment.ProcessPath ?? Path.Combine(AppContext.BaseDirectory, "TaskbarStats.exe");

    private static string? ReadTarget()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath);
        return (key?.GetValue(ValueName) as string)?.Trim().Trim('"');
    }

    public static bool IsEnabled()
    {
        try
        {
            return string.Equals(ReadTarget(), ExePath, StringComparison.OrdinalIgnoreCase)
                && File.Exists(ExePath);
        }
        catch (Exception ex)
        {
            CrashLog.Write("startup: read failed", ex);
            return false;
        }
    }

    public static bool RepairMissingTarget()
    {
        try
        {
            string? target = ReadTarget();
            if (string.IsNullOrEmpty(target) || !Path.IsPathFullyQualified(target)
                || !target.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
                || target.Contains('"') || !Path.GetFileName(target).StartsWith("TaskbarStats", StringComparison.OrdinalIgnoreCase)
                || File.Exists(target))
                return true;

            CrashLog.Write("startup: previous executable missing");
            return SetEnabled(true);
        }
        catch (Exception ex)
        {
            CrashLog.Write("startup: repair failed", ex);
            return false;
        }
    }

    public static bool SetEnabled(bool enabled)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath);
            if (enabled)
            {
                if (!File.Exists(ExePath) || ExePath.Length + 2 > 260 ||
                    Path.GetFileName(ExePath).Equals("dotnet.exe", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Invalid startup executable");
                key.SetValue(ValueName, $"\"{ExePath}\"");
            }
            else
            {
                key.DeleteValue(ValueName, throwOnMissingValue: false);
            }

            string? actual = ReadTarget();
            if (enabled ? !string.Equals(actual, ExePath, StringComparison.OrdinalIgnoreCase) : actual != null)
                throw new IOException("Startup registration did not persist");
            CrashLog.Write($"startup: enabled={enabled}");
            return true;
        }
        catch (Exception ex)
        {
            CrashLog.Write("startup: registration failed", ex);
            return false;
        }
    }
}
