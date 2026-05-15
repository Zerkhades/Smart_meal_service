namespace SmartMealService.WpfApp;

public interface IChangeLogger
{
    void LogVariableChanged(string name, string oldValue, string newValue);
}
