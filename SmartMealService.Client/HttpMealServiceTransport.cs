using SmartMealService.Client.Models;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace SmartMealService.Client;

public sealed class HttpMealServiceTransport : IMealServiceTransport
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly MealServiceClientOptions _options;

    public HttpMealServiceTransport(HttpClient httpClient, MealServiceClientOptions options)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options ?? throw new ArgumentNullException(nameof(options));

        if (_options.Endpoint is null)
        {
            throw new ArgumentException("Endpoint must be specified.", nameof(options));
        }
    }

    public async Task<IReadOnlyList<Dish>> GetDishesAsync(CancellationToken cancellationToken = default)
    {
        using JsonDocument response = await SendAsync(
            new MealServiceRequest<GetMenuCommandParameters>
            {
                Command = _options.GetDishesRequestName,
                CommandParameters = new GetMenuCommandParameters
                {
                    WithPrice = true
                }
            },
            cancellationToken);

        EnsureSuccess(response.RootElement);

        JsonElement dishesElement = FindPayloadElement(response.RootElement);
        return ReadDishes(dishesElement);
    }

    public async Task<MealServiceResult> SendOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);

        using JsonDocument response = await SendAsync(
            new MealServiceRequest<SendOrderCommandParameters>
            {
                Command = _options.CreateOrderRequestName,
                CommandParameters = new SendOrderCommandParameters
                {
                    OrderId = order.Id,
                    MenuItems = [.. order.OrderItems.Select(item => new SendOrderMenuItem
                    {
                        Id = item.Id,
                        Quantity = item.Quantity.ToString("0.################", CultureInfo.InvariantCulture)
                    })]
                }
            },
            cancellationToken);

        JsonElement root = response.RootElement;
        return new MealServiceResult
        {
            Success = ReadSuccess(root),
            ErrorMessage = ReadString(root, "ErrorMessage") ?? ReadString(root, "error_message")
        };
    }

    private async Task<JsonDocument> SendAsync<TRequest>(TRequest request, CancellationToken cancellationToken)
    {
        using HttpRequestMessage message = new(HttpMethod.Post, _options.Endpoint)
        {
            Content = JsonContent.Create(request, options: JsonOptions)
        };

        if (!string.IsNullOrEmpty(_options.UserName) || !string.IsNullOrEmpty(_options.Password))
        {
            string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_options.UserName}:{_options.Password}"));
            message.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        }

        using HttpResponseMessage response = await _httpClient.SendAsync(message, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using Stream contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);

        try
        {
            return await JsonDocument.ParseAsync(contentStream, cancellationToken: cancellationToken);
        }
        catch (JsonException exception)
        {
            throw new MealServiceException("Server returned invalid JSON.", exception);
        }
    }

    private static void EnsureSuccess(JsonElement root)
    {
        if (!ReadSuccess(root))
        {
            string errorMessage = ReadString(root, "ErrorMessage")
                ?? ReadString(root, "error_message")
                ?? "Server returned Success = false.";

            throw new MealServiceException(errorMessage);
        }
    }

    private static bool ReadSuccess(JsonElement root)
    {
        return TryGetProperty(root, "Success", out JsonElement successElement)
            && successElement.ValueKind == JsonValueKind.True;
    }

    private static string? ReadString(JsonElement root, string propertyName)
    {
        return TryGetProperty(root, propertyName, out JsonElement element) && element.ValueKind == JsonValueKind.String
            ? element.GetString()
            : null;
    }

    private static List<Dish> ReadDishes(JsonElement dishesElement)
    {
        List<Dish> dishes = [];

        foreach (JsonElement dishElement in dishesElement.EnumerateArray())
        {
            dishes.Add(new Dish
            {
                Id = ReadString(dishElement, "Id") ?? string.Empty,
                Article = ReadString(dishElement, "Article") ?? string.Empty,
                Name = ReadString(dishElement, "Name") ?? string.Empty,
                Price = ReadDecimal(dishElement, "Price"),
                IsWeighted = ReadBoolean(dishElement, "IsWeighted") ?? ReadBoolean(dishElement, "is_weighted") ?? false,
                FullPath = ReadString(dishElement, "FullPath") ?? ReadString(dishElement, "full_path") ?? string.Empty,
                Barcodes = ReadStringArray(dishElement, "Barcodes") ?? ReadStringArray(dishElement, "barcodes") ?? []
            });
        }

        return dishes;
    }

    private static decimal ReadDecimal(JsonElement root, string propertyName)
    {
        return TryGetProperty(root, propertyName, out JsonElement element) && element.ValueKind == JsonValueKind.Number
            ? element.GetDecimal()
            : 0;
    }

    private static bool? ReadBoolean(JsonElement root, string propertyName)
    {
        return TryGetProperty(root, propertyName, out JsonElement element)
            ? element.ValueKind switch
            {
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                _ => null
            }
            : null;
    }

    private static IReadOnlyCollection<string>? ReadStringArray(JsonElement root, string propertyName)
    {
        if (!TryGetProperty(root, propertyName, out JsonElement element) || element.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        return [.. element.EnumerateArray()
            .Where(item => item.ValueKind == JsonValueKind.String)
            .Select(item => item.GetString() ?? string.Empty)];
    }

    private static JsonElement FindPayloadElement(JsonElement root)
    {
        foreach (string propertyName in new[] { "MenuItems", "menu_items", "Dishes", "Items", "Data", "Result" })
        {
            if (TryGetProperty(root, propertyName, out JsonElement element))
            {
                if (element.ValueKind == JsonValueKind.Array)
                {
                    return element;
                }

                if (TryGetProperty(element, "MenuItems", out JsonElement nestedMenuItems)
                    && nestedMenuItems.ValueKind == JsonValueKind.Array)
                {
                    return nestedMenuItems;
                }

                if (TryGetProperty(element, "menu_items", out JsonElement nestedSnakeMenuItems)
                    && nestedSnakeMenuItems.ValueKind == JsonValueKind.Array)
                {
                    return nestedSnakeMenuItems;
                }

                if (TryGetProperty(element, "Dishes", out JsonElement nestedDishes)
                    && nestedDishes.ValueKind == JsonValueKind.Array)
                {
                    return nestedDishes;
                }

                if (TryGetProperty(element, "Items", out JsonElement nestedItems)
                    && nestedItems.ValueKind == JsonValueKind.Array)
                {
                    return nestedItems;
                }
            }
        }

        throw new MealServiceException("Server response does not contain a menu items array.");
    }

    private static bool TryGetProperty(JsonElement element, string propertyName, out JsonElement value)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (JsonProperty property in element.EnumerateObject())
            {
                if (string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
                {
                    value = property.Value;
                    return true;
                }
            }
        }

        value = default;
        return false;
    }
}
