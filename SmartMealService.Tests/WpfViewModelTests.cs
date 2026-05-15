using System.ComponentModel;
using SmartMealService.WpfApp;

namespace SmartMealService.Tests;

public sealed class WpfViewModelTests
{
    [Fact]
    public void Constructor_LoadsConfiguredVariablesFromStore()
    {
        FakeEnvironmentVariableStore store = new(["SMS_URL", "SMS_TOKEN"]);
        AppSettings settings = new()
        {
            EnvironmentVariables = ["SMS_URL", "SMS_TOKEN"],
            DefaultValue = "default"
        };

        MainWindowViewModel viewModel = new(settings, store);

        Assert.Equal(["SMS_URL", "SMS_TOKEN"], viewModel.Variables.Select(variable => variable.Name));
        Assert.Equal(["value-SMS_URL", "value-SMS_TOKEN"], viewModel.Variables.Select(variable => variable.Value));
        Assert.Equal(["value-SMS_URL", "value-SMS_TOKEN"], viewModel.Variables.Select(variable => variable.OriginalValue));
        Assert.Equal(2, store.Reads.Count);
        Assert.All(store.Reads, read => Assert.Equal("default", read.DefaultValue));
    }

    [Fact]
    public void Constructor_WhenVariablesAreEmpty_Throws()
    {
        AppSettings settings = new() { EnvironmentVariables = [] };

        Assert.Throws<InvalidOperationException>(() => new MainWindowViewModel(settings, new FakeEnvironmentVariableStore([])));
    }

    [Fact]
    public void SaveVariable_WhenEntryIsNull_DoesNothing()
    {
        FakeEnvironmentVariableStore store = new(["SMS_URL"]);
        MainWindowViewModel viewModel = CreateViewModel(store);

        viewModel.SaveVariable(null);

        Assert.Empty(store.SavedEntries);
    }

    [Fact]
    public void SaveVariableCommand_SavesSelectedEntry()
    {
        FakeEnvironmentVariableStore store = new(["SMS_URL"]);
        MainWindowViewModel viewModel = CreateViewModel(store);
        EnvironmentVariableEntry entry = viewModel.Variables.Single();
        entry.Value = "changed";

        viewModel.SaveVariableCommand.Execute(entry);

        Assert.Same(entry, Assert.Single(store.SavedEntries));
    }

    [Fact]
    public void SaveAllCommand_SavesEveryEntry()
    {
        FakeEnvironmentVariableStore store = new(["SMS_URL", "SMS_TOKEN"]);
        MainWindowViewModel viewModel = new(
            new AppSettings { EnvironmentVariables = ["SMS_URL", "SMS_TOKEN"], DefaultValue = "default" },
            store);

        viewModel.SaveAllCommand.Execute(null);

        Assert.Equal(["SMS_URL", "SMS_TOKEN"], store.SavedEntries.Select(entry => entry.Name));
    }

    [Fact]
    public void EnvironmentVariableEntry_WhenValueChanges_RaisesPropertyChanged()
    {
        EnvironmentVariableEntry entry = new();
        List<string?> propertyNames = [];
        entry.PropertyChanged += (_, eventArgs) => propertyNames.Add(eventArgs.PropertyName);

        entry.Value = "new";
        entry.Value = "new";

        Assert.Equal(["Value"], propertyNames);
    }

    private static MainWindowViewModel CreateViewModel(FakeEnvironmentVariableStore store)
    {
        return new MainWindowViewModel(
            new AppSettings { EnvironmentVariables = ["SMS_URL"], DefaultValue = "default" },
            store);
    }

    private sealed class FakeEnvironmentVariableStore(IReadOnlyCollection<string> names) : IEnvironmentVariableStore
    {
        public List<(string Name, string DefaultValue)> Reads { get; } = [];

        public List<EnvironmentVariableEntry> SavedEntries { get; } = [];

        public string ReadOrInitialize(string name, string defaultValue)
        {
            Assert.Contains(name, names);
            Reads.Add((name, defaultValue));
            return $"value-{name}";
        }

        public void Save(EnvironmentVariableEntry entry)
        {
            SavedEntries.Add(entry);
        }
    }
}
