using SmartMealService.Client;

namespace SmartMealService.ConsoleApp;

internal static class OrderInputParser
{
    public static bool TryParse(
        string? input,
        IReadOnlyDictionary<string, Dish> dishesByArticle,
        out Dictionary<string, double> items,
        out string error)
    {
        items = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            error = "Input cannot be empty.";
            return false;
        }

        string[] positions = input.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (string position in positions)
        {
            string[] parts = position.Split(':', StringSplitOptions.TrimEntries);

            if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]))
            {
                error = $"Invalid order item '{position}'.";
                return false;
            }

            string article = parts[0];

            if (!dishesByArticle.ContainsKey(article))
            {
                error = $"Article '{article}' was not found.";
                return false;
            }

            if (!double.TryParse(parts[1], System.Globalization.CultureInfo.InvariantCulture, out double quantity)
                && !double.TryParse(parts[1], System.Globalization.CultureInfo.CurrentCulture, out quantity))
            {
                error = $"Quantity for article '{article}' must be a number.";
                return false;
            }

            if (quantity <= 0)
            {
                error = $"Quantity for article '{article}' must be greater than zero.";
                return false;
            }

            items[article] = items.TryGetValue(article, out double existingQuantity)
                ? existingQuantity + quantity
                : quantity;
        }

        if (items.Count == 0)
        {
            error = "Order item list is empty.";
            return false;
        }

        return true;
    }
}
