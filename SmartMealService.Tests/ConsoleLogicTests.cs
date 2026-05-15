using SmartMealService.Client;
using SmartMealService.ConsoleApp;

namespace SmartMealService.Tests;

public sealed class ConsoleLogicTests
{
    [Fact]
    public void TryParse_WhenInputIsValid_AggregatesQuantitiesByArticle()
    {
        Dictionary<string, Dish> dishes = CreateDishMap();

        bool success = OrderInputParser.TryParse("a1:2; A1:0.5; B2:3", dishes, out Dictionary<string, double> items, out string error);

        Assert.True(success, error);
        Assert.Equal(2.5, items["a1"]);
        Assert.Equal(3, items["B2"]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("A1")]
    [InlineData("missing:1")]
    [InlineData("A1:not-number")]
    [InlineData("A1:0")]
    [InlineData("A1:-1")]
    public void TryParse_WhenInputIsInvalid_ReturnsError(string input)
    {
        bool success = OrderInputParser.TryParse(input, CreateDishMap(), out Dictionary<string, double> items, out string error);

        Assert.False(success);
        Assert.Empty(items);
        Assert.False(string.IsNullOrWhiteSpace(error));
    }

    [Fact]
    public void CreateOrder_MapsArticlesToDishIds()
    {
        Dictionary<string, double> items = new(StringComparer.OrdinalIgnoreCase)
        {
            ["A1"] = 2,
            ["B2"] = 1
        };

        var order = OrderFactory.Create(items, [.. CreateDishMap().Values]);

        Assert.False(string.IsNullOrWhiteSpace(order.Id));
        Assert.Contains(order.OrderItems, item => item.Id == "dish-a" && item.Quantity == 2);
        Assert.Contains(order.OrderItems, item => item.Id == "dish-b" && item.Quantity == 1);
    }

    [Fact]
    public void ClientOptionsFactory_MapsSettings()
    {
        MealServiceSettings settings = new()
        {
            Transport = "grpc",
            Endpoint = "https://meal.example",
            UserName = "user",
            Password = "pass",
            GetDishesRequestName = "Get",
            CreateOrderRequestName = "Create"
        };

        var options = MealServiceClientOptionsFactory.Create(settings);

        Assert.Equal(MealServiceTransport.Grpc, options.Transport);
        Assert.Equal(new Uri("https://meal.example"), options.Endpoint);
        Assert.Equal("user", options.UserName);
        Assert.Equal("pass", options.Password);
        Assert.Equal("Get", options.GetDishesRequestName);
        Assert.Equal("Create", options.CreateOrderRequestName);
    }

    [Fact]
    public void ClientOptionsFactory_WhenEndpointIsMissing_Throws()
    {
        MealServiceSettings settings = new() { Endpoint = " " };

        Assert.Throws<InvalidOperationException>(() => MealServiceClientOptionsFactory.Create(settings));
    }

    private static Dictionary<string, Dish> CreateDishMap()
    {
        return new Dictionary<string, Dish>(StringComparer.OrdinalIgnoreCase)
        {
            ["A1"] = new() { Id = "dish-a", Article = "A1", Name = "Soup" },
            ["B2"] = new() { Id = "dish-b", Article = "B2", Name = "Salad" }
        };
    }
}
