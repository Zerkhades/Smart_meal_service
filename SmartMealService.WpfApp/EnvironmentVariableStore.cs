namespace SmartMealService.WpfApp;

internal sealed class EnvironmentVariableStore : IEnvironmentVariableStore
{
    private const EnvironmentVariableTarget Target = EnvironmentVariableTarget.User;

    private readonly IChangeLogger _logger;

    public EnvironmentVariableStore(IChangeLogger logger)
    {
        _logger = logger;
    }

    public string ReadOrInitialize(string name, string defaultValue)
    {
        string? currentValue = Environment.GetEnvironmentVariable(name, Target);

        if (currentValue is not null)
        {
            return currentValue;
        }

        Environment.SetEnvironmentVariable(name, defaultValue, Target);
        _logger.LogVariableChanged(name, "<missing>", defaultValue);
        return defaultValue;
    }

    public void Save(EnvironmentVariableEntry entry)
    {
        if (entry.Value == entry.OriginalValue)
        {
            return;
        }

        Environment.SetEnvironmentVariable(entry.Name, entry.Value, Target);
        _logger.LogVariableChanged(entry.Name, entry.OriginalValue, entry.Value);
        entry.OriginalValue = entry.Value;
    }
}
