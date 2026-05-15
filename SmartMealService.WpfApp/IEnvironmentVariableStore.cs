namespace SmartMealService.WpfApp;

public interface IEnvironmentVariableStore
{
    string ReadOrInitialize(string name, string defaultValue);

    void Save(EnvironmentVariableEntry entry);
}
