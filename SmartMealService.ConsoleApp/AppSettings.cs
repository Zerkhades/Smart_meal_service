namespace SmartMealService.ConsoleApp;

internal sealed class AppSettings
{
    public MealServiceSettings MealService { get; init; } = new();
}

internal sealed class MealServiceSettings
{
    public string Transport { get; init; } = "Http";

    public string Endpoint { get; init; } = string.Empty;

    public string UserName { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;

    public string GetDishesRequestName { get; init; } = "GetMenu";

    public string CreateOrderRequestName { get; init; } = "SendOrder";
}
