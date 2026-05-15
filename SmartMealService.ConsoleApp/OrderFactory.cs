using SmartMealService.Client;
using SmartMealService.Client.Models;

namespace SmartMealService.ConsoleApp;

internal static class OrderFactory
{
    public static Order Create(IReadOnlyDictionary<string, double> items, IReadOnlyList<Dish> dishes)
    {
        Dictionary<string, Dish> dishesByArticle = dishes
            .ToDictionary(dish => dish.Article, StringComparer.OrdinalIgnoreCase);

        return new Order
        {
            Id = Guid.NewGuid().ToString("N"),
            OrderItems = [.. items.Select(item => new OrderItem
            {
                Id = dishesByArticle[item.Key].Id,
                Quantity = item.Value
            })]
        };
    }
}
