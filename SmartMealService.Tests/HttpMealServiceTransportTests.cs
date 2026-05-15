using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using SmartMealService.Client;
using SmartMealService.Client.Models;

namespace SmartMealService.Tests;

public sealed class HttpMealServiceTransportTests
{
    [Fact]
    public async Task GetDishesAsync_SendsConfiguredRequestAndReturnsDishes()
    {
        RecordingHandler handler = new("""
            {
              "Command": "GetMenu",
              "Success": true,
              "ErrorMessage": "",
              "Data": {
                "MenuItems": [
                  {
                    "Id": "1",
                    "Article": "A1",
                    "Name": "Soup",
                    "Price": 12.5,
                    "IsWeighted": true,
                    "FullPath": "Lunch\\Soup",
                    "Barcodes": ["111"]
                  }
                ]
              }
            }
            """);
        HttpMealServiceTransport transport = CreateTransport(handler, userName: "user", password: "pass", getDishesRequestName: "GetMenu");

        IReadOnlyList<Dish> dishes = await transport.GetDishesAsync();

        Dish dish = Assert.Single(dishes);
        Assert.Equal("1", dish.Id);
        Assert.Equal("A1", dish.Article);
        Assert.Equal(12.5m, dish.Price);
        Assert.True(dish.IsWeighted);
        Assert.Equal(@"Lunch\Soup", dish.FullPath);
        Assert.Equal(["111"], dish.Barcodes);
        Assert.Equal("GetMenu", handler.RequestJson.RootElement.GetProperty("Command").GetString());
        Assert.True(handler.RequestJson.RootElement.GetProperty("CommandParameters").GetProperty("WithPrice").GetBoolean());
        Assert.Equal(new Uri("https://meal.example/api"), handler.RequestUri);
        Assert.Equal("Basic", handler.Authorization?.Scheme);
        Assert.Equal(Convert.ToBase64String(Encoding.UTF8.GetBytes("user:pass")), handler.Authorization?.Parameter);
    }

    [Fact]
    public async Task GetDishesAsync_WhenServerReportsFailure_ThrowsMealServiceException()
    {
        RecordingHandler handler = new("""{"Command":"GetMenu","Success":false,"ErrorMessage":"No menu"}""");
        HttpMealServiceTransport transport = CreateTransport(handler);

        MealServiceException exception = await Assert.ThrowsAsync<MealServiceException>(() => transport.GetDishesAsync());

        Assert.Equal("No menu", exception.Message);
    }

    [Fact]
    public async Task GetDishesAsync_WhenPayloadIsMissing_ThrowsMealServiceException()
    {
        RecordingHandler handler = new("""{"Command":"GetMenu","Success":true,"Data":{"Count":0}}""");
        HttpMealServiceTransport transport = CreateTransport(handler);

        MealServiceException exception = await Assert.ThrowsAsync<MealServiceException>(() => transport.GetDishesAsync());

        Assert.Equal("Server response does not contain a menu items array.", exception.Message);
    }

    [Fact]
    public async Task GetDishesAsync_WhenJsonIsInvalid_ThrowsMealServiceException()
    {
        RecordingHandler handler = new("not json");
        HttpMealServiceTransport transport = CreateTransport(handler);

        MealServiceException exception = await Assert.ThrowsAsync<MealServiceException>(() => transport.GetDishesAsync());

        Assert.Equal("Server returned invalid JSON.", exception.Message);
        Assert.IsAssignableFrom<JsonException>(exception.InnerException);
    }

    [Fact]
    public async Task SendOrderAsync_SendsConfiguredRequestAndReturnsResult()
    {
        RecordingHandler handler = new("""{"Command":"SendOrder","Success":false,"ErrorMessage":"Rejected"}""");
        HttpMealServiceTransport transport = CreateTransport(handler, createOrderRequestName: "SendOrder");
        Order order = new()
        {
            Id = "order-1",
            OrderItems =
            [
                new OrderItem { Id = "dish-1", Quantity = 2 },
                new OrderItem { Id = "dish-2", Quantity = 0.408 }
            ]
        };

        MealServiceResult result = await transport.SendOrderAsync(order);

        Assert.False(result.Success);
        Assert.Equal("Rejected", result.ErrorMessage);
        Assert.Equal("SendOrder", handler.RequestJson.RootElement.GetProperty("Command").GetString());
        JsonElement parameters = handler.RequestJson.RootElement.GetProperty("CommandParameters");
        Assert.Equal("order-1", parameters.GetProperty("OrderId").GetString());
        Assert.Equal("dish-1", parameters.GetProperty("MenuItems")[0].GetProperty("Id").GetString());
        Assert.Equal("2", parameters.GetProperty("MenuItems")[0].GetProperty("Quantity").GetString());
        Assert.Equal("dish-2", parameters.GetProperty("MenuItems")[1].GetProperty("Id").GetString());
        Assert.Equal("0.408", parameters.GetProperty("MenuItems")[1].GetProperty("Quantity").GetString());
    }

    [Fact]
    public async Task SendOrderAsync_WhenOrderIsNull_Throws()
    {
        HttpMealServiceTransport transport = CreateTransport(new RecordingHandler("""{"Success":true}"""));

        await Assert.ThrowsAsync<ArgumentNullException>(() => transport.SendOrderAsync(null!));
    }

    private static HttpMealServiceTransport CreateTransport(
        RecordingHandler handler,
        string userName = "",
        string password = "",
        string getDishesRequestName = "GetMenu",
        string createOrderRequestName = "SendOrder")
    {
        HttpClient httpClient = new(handler);
        MealServiceClientOptions options = new()
        {
            Endpoint = new Uri("https://meal.example/api"),
            UserName = userName,
            Password = password,
            GetDishesRequestName = getDishesRequestName,
            CreateOrderRequestName = createOrderRequestName
        };

        return new HttpMealServiceTransport(httpClient, options);
    }

    private sealed class RecordingHandler(string responseBody) : HttpMessageHandler
    {
        public AuthenticationHeaderValue? Authorization { get; private set; }

        public JsonDocument RequestJson { get; private set; } = default!;

        public Uri? RequestUri { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Authorization = request.Headers.Authorization;
            RequestUri = request.RequestUri;
            RequestJson = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseBody, Encoding.UTF8, "application/json")
            };
        }
    }
}
