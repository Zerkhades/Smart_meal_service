using Microsoft.Extensions.Configuration;
using SmartMealService.Client;
using SmartMealService.Client.Models;
using SmartMealService.ConsoleApp;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

string logFileName = $"test-sms-console-app-{DateTime.Now:yyyyMMdd}.log";
await using StreamWriter logWriter = new(logFileName, append: true, encoding: System.Text.Encoding.UTF8)
{
    AutoFlush = true
};

using ConsoleMirrorTextWriter outputWriter = new(Console.Out, logWriter);
Console.SetOut(outputWriter);
Console.SetError(outputWriter);

try
{
    IConfigurationRoot configuration = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
        .Build();

    AppSettings settings = configuration.Get<AppSettings>() ?? new AppSettings();
    string connectionString = configuration.GetConnectionString("MealDatabase")
        ?? throw new InvalidOperationException("Connection string 'MealDatabase' is not configured.");

    using CancellationTokenSource cancellationTokenSource = new();
    Console.CancelKeyPress += (_, eventArgs) =>
    {
        eventArgs.Cancel = true;
        cancellationTokenSource.Cancel();
    };

    DishRepository repository = new(connectionString);
    await repository.InitializeAsync(cancellationTokenSource.Token);

    using MealServiceClient client = MealServiceClient.Create(MealServiceClientOptionsFactory.Create(settings.MealService));

    IReadOnlyList<Dish> dishes;
    try
    {
        dishes = await client.GetDishesAsync(cancellationTokenSource.Token);
    }
    catch (MealServiceException exception)
    {
        Console.WriteLine(exception.Message);
        return;
    }

    await repository.SaveDishesAsync(dishes, cancellationTokenSource.Token);

    foreach (Dish dish in dishes)
    {
        Console.WriteLine($"{dish.Name} - {dish.Article} - {dish.Price:0.##}");
    }

    Order order = OrderFactory.Create(ReadOrderItems(dishes, logWriter), dishes);
    MealServiceResult result = await client.SendOrderAsync(order, cancellationTokenSource.Token);

    Console.WriteLine(result.Success
        ? "Success"
        : result.ErrorMessage ?? "Server returned an unsuccessful response.");
}
catch (OperationCanceledException)
{
    Console.WriteLine("Operation canceled.");
}
catch (Exception exception)
{
    Console.WriteLine(exception.Message);
}
finally
{
    Console.Out.Flush();
}

static IReadOnlyDictionary<string, double> ReadOrderItems(IReadOnlyList<Dish> dishes, TextWriter inputLogWriter)
{
    Dictionary<string, Dish> dishesByArticle = dishes
        .Where(dish => !string.IsNullOrWhiteSpace(dish.Article))
        .ToDictionary(dish => dish.Article, StringComparer.OrdinalIgnoreCase);

    while (true)
    {
        Console.WriteLine("Enter order items as Code1:Quantity1;Code2:Quantity2;...");
        string? input = Console.ReadLine();
        inputLogWriter.WriteLine(input);
        inputLogWriter.Flush();

        if (OrderInputParser.TryParse(input, dishesByArticle, out Dictionary<string, double> items, out string error))
        {
            return items;
        }

        Console.WriteLine(error);
    }
}
