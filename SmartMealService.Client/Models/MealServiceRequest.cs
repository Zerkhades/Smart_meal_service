using System.Text.Json.Serialization;

namespace SmartMealService.Client.Models;

internal sealed class MealServiceRequest<TPayload>
{
    [JsonPropertyName("Command")]
    public string Command { get; init; } = string.Empty;

    [JsonPropertyName("CommandParameters")]
    public TPayload? CommandParameters { get; init; }
}

internal sealed class GetMenuCommandParameters
{
    [JsonPropertyName("WithPrice")]
    public bool WithPrice { get; init; }
}

internal sealed class SendOrderCommandParameters
{
    [JsonPropertyName("OrderId")]
    public string OrderId { get; init; } = string.Empty;

    [JsonPropertyName("MenuItems")]
    public IReadOnlyCollection<SendOrderMenuItem> MenuItems { get; init; } = [];
}

internal sealed class SendOrderMenuItem
{
    [JsonPropertyName("Id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("Quantity")]
    public string Quantity { get; init; } = string.Empty;
}
