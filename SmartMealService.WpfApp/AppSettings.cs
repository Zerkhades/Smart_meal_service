namespace SmartMealService.WpfApp;

public sealed class AppSettings
{
    public string[] EnvironmentVariables { get; init; } = [];

    public string DefaultValue { get; init; } = string.Empty;
}
