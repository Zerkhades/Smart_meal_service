using System.IO;

namespace SmartMealService.WpfApp;

internal sealed class FileChangeLogger : IChangeLogger
{
    private readonly string _logPath;

    public FileChangeLogger()
    {
        _logPath = Path.Combine(AppContext.BaseDirectory, $"test-sms-wpf-app-{DateTime.Now:yyyyMMdd}.log");
    }

    public void LogVariableChanged(string name, string oldValue, string newValue)
    {
        string message = string.Join(
            " | ",
            DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"),
            "Environment variable changed",
            $"Name={name}",
            $"OldValue={oldValue}",
            $"NewValue={newValue}");

        File.AppendAllText(_logPath, message + Environment.NewLine);
    }
}
