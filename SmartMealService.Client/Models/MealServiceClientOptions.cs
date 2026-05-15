namespace SmartMealService.Client.Models;

public sealed class MealServiceClientOptions
{
    public MealServiceTransport Transport { get; init; } = MealServiceTransport.Http;

    public Uri Endpoint { get; init; } = default!;

    public string UserName { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;

    public string GetDishesRequestName { get; init; } = "GetMenu";

    public string CreateOrderRequestName { get; init; } = "SendOrder";
}
