using System.Text;

namespace ConsoleApp.Logging;

public static class FileLogger
{
    private static readonly string LogFileName = $"test-sms-console-app-{DateTime.Now:yyyyMMdd}.log";
    private static readonly object LockObj = new();

    public static void Log(string message)
    {
        lock (LockObj)
        {
            File.AppendAllText(LogFileName, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}{Environment.NewLine}", Encoding.UTF8);
        }
    }

}