using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartMealService.Client.Models;

/// <summary>
/// Order sent to the meal service.
/// </summary>
public sealed class Order
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("order_items")]
    public IReadOnlyCollection<OrderItem> OrderItems { get; init; } = [];

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
