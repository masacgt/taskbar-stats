using System.IO;

namespace TaskbarStats.Utils;

/// <summary>
/// クラッシュ情報を %LOCALAPPDATA%\TaskbarStats\crash.log に書き出す。
/// </summary>
public static class CrashLog
{
    private static readonly object Lock = new();

    public static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "TaskbarStats",
        "crash.log");

    public static void Write(string title, Exception? ex = null)
    {
        try
        {
            string path = FilePath;
            string? dir = Path.GetDirectoryName(path);
            if (string.IsNullOrEmpty(dir))
            {
                return;
            }
            string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {title}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}";
            lock (Lock)
            {
                Directory.CreateDirectory(dir);
                if (File.Exists(path) && new FileInfo(path).Length >= 4 * 1024 * 1024)
                    File.Move(path, path + ".previous", overwrite: true);
                File.AppendAllText(path, entry);
            }
        }
        catch
        {
        }
    }
}
