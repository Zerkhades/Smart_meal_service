using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SmartMealService.WpfApp;

public sealed class MainWindowViewModel
{
    private readonly IEnvironmentVariableStore _store;

    public MainWindowViewModel(AppSettings settings, IEnvironmentVariableStore store)
    {
        if (settings.EnvironmentVariables.Length == 0)
        {
            throw new InvalidOperationException("Configuration must contain at least one environment variable name.");
        }

        _store = store;

        Variables = new ObservableCollection<EnvironmentVariableEntry>(
            settings.EnvironmentVariables.Select(name =>
            {
                string value = _store.ReadOrInitialize(name, settings.DefaultValue);

                return new EnvironmentVariableEntry
                {
                    Name = name,
                    Value = value,
                    OriginalValue = value
                };
            }));

        SaveVariableCommand = new RelayCommand<EnvironmentVariableEntry>(SaveVariable);
        SaveAllCommand = new RelayCommand(SaveAll);
    }

    public ObservableCollection<EnvironmentVariableEntry> Variables { get; }

    public ICommand SaveVariableCommand { get; }

    public ICommand SaveAllCommand { get; }

    public void SaveVariable(EnvironmentVariableEntry? entry)
    {
        if (entry is null)
        {
            return;
        }

        _store.Save(entry);
    }

    public void SaveAll()
    {
        foreach (EnvironmentVariableEntry entry in Variables)
        {
            _store.Save(entry);
        }
    }
}
