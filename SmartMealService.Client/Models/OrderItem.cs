using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartMealService.Client.Models;

public sealed class OrderItem
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("quantity")]
    public double Quantity { get; init; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
