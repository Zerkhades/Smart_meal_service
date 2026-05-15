namespace SmartMealService.Client.Models;

public sealed class MealServiceResult
{
    public bool Success { get; init; }

    public string? ErrorMessage { get; init; }
}
