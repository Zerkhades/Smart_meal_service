namespace SmartMealService.Client;

public sealed class MealServiceException : Exception
{
    public MealServiceException(string message)
        : base(message)
    {
    }

    public MealServiceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
