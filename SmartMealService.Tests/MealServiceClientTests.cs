using SmartMealService.Client;
using SmartMealService.Client.Models;

namespace SmartMealService.Tests;

public sealed class MealServiceClientTests
{
    [Fact]
    public void Constructor_WhenTransportIsNull_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new MealServiceClient(null!));
    }

    [Fact]
    public async Task GetDishesAsync_ForwardsCallToTransport()
    {
        using CancellationTokenSource cancellationTokenSource = new();
        FakeTransport transport = new();
        MealServiceClient client = new(transport);

        IReadOnlyList<Dish> dishes = await client.GetDishesAsync(cancellationTokenSource.Token);

        Assert.Single(dishes);
        Assert.Equal(cancellationTokenSource.Token, transport.GetDishesCancellationToken);
    }

    [Fact]
    public async Task SendOrderAsync_ForwardsOrderToTransport()
    {
        using CancellationTokenSource cancellationTokenSource = new();
        FakeTransport transport = new();
        MealServiceClient client = new(transport);
        Order order = new() { Id = "order-1" };

        MealServiceResult result = await client.SendOrderAsync(order, cancellationTokenSource.Token);

        Assert.True(result.Success);
        Assert.Same(order, transport.SentOrder);
        Assert.Equal(cancellationTokenSource.Token, transport.SendOrderCancellationToken);
    }

    [Fact]
    public void Create_WhenOptionsAreNull_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => MealServiceClient.Create(null!));
    }

    [Fact]
    public void Create_WhenEndpointIsMissing_Throws()
    {
        MealServiceClientOptions options = new();

        ArgumentException exception = Assert.Throws<ArgumentException>(() => MealServiceClient.Create(options));
        Assert.Equal("options", exception.ParamName);
    }

    private sealed class FakeTransport : IMealServiceTransport
    {
        public CancellationToken GetDishesCancellationToken { get; private set; }

        public CancellationToken SendOrderCancellationToken { get; private set; }

        public Order? SentOrder { get; private set; }

        public Task<IReadOnlyList<Dish>> GetDishesAsync(CancellationToken cancellationToken = default)
        {
            GetDishesCancellationToken = cancellationToken;
            IReadOnlyList<Dish> dishes = [new() { Id = "dish-1", Article = "A1", Name = "Soup" }];
            return Task.FromResult(dishes);
        }

        public Task<MealServiceResult> SendOrderAsync(Order order, CancellationToken cancellationToken = default)
        {
            SentOrder = order;
            SendOrderCancellationToken = cancellationToken;
            return Task.FromResult(new MealServiceResult { Success = true });
        }
    }
}
