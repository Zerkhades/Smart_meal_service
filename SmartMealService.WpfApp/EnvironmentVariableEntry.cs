using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SmartMealService.WpfApp;

public sealed class EnvironmentVariableEntry : INotifyPropertyChanged
{
    private string _value = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Name { get; init; } = string.Empty;

    public string Value
    {
        get => _value;
        set
        {
            if (_value == value)
            {
                return;
            }

            _value = value;
            OnPropertyChanged();
        }
    }

    public string Comment { get; init; } = "User";

    public string OriginalValue { get; set; } = string.Empty;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
