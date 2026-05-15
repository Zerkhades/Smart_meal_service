using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartMealService.Client;

/// <summary>
/// Dish returned by the meal service.
/// </summary>
public sealed class Dish
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("article")]
    public string Article { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("price")]
    public decimal Price { get; init; }

    [JsonPropertyName("is_weighted")]
    public bool IsWeighted { get; init; }

    [JsonPropertyName("full_path")]
    public string FullPath { get; init; } = string.Empty;

    [JsonPropertyName("barcodes")]
    public IReadOnlyCollection<string> Barcodes { get; init; } = Array.Empty<string>();

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
