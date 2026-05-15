using SmartMealService.Client.Models;

namespace SmartMealService.Client;

public interface IMealServiceTransport
{
    Task<IReadOnlyList<Dish>> GetDishesAsync(CancellationToken cancellationToken = default);

    Task<MealServiceResult> SendOrderAsync(Order order, CancellationToken cancellationToken = default);
}
