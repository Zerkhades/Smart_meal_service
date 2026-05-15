using SmartMealService.Client;
using SmartMealService.Client.Models;

namespace SmartMealService.ConsoleApp;

internal static class MealServiceClientOptionsFactory
{
    public static MealServiceClientOptions Create(MealServiceSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.Endpoint))
        {
            throw new InvalidOperationException("Meal service endpoint is not configured.");
        }

        return new MealServiceClientOptions
        {
            Transport = Enum.Parse<MealServiceTransport>(settings.Transport, ignoreCase: true),
            Endpoint = new Uri(settings.Endpoint),
            UserName = settings.UserName,
            Password = settings.Password,
            GetDishesRequestName = settings.GetDishesRequestName,
            CreateOrderRequestName = settings.CreateOrderRequestName
        };
    }
}
