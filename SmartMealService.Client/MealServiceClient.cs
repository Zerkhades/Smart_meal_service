using Grpc.Net.Client;
using SmartMealService.Client.Models;

namespace SmartMealService.Client;

public sealed class MealServiceClient : IMealServiceTransport, IDisposable
{
    private readonly IMealServiceTransport _transport;
    private readonly IDisposable? _ownedResource;

    public MealServiceClient(IMealServiceTransport transport)
    {
        _transport = transport ?? throw new ArgumentNullException(nameof(transport));
    }

    private MealServiceClient(IMealServiceTransport transport, IDisposable ownedResource)
        : this(transport)
    {
        _ownedResource = ownedResource;
    }

    public static MealServiceClient Create(MealServiceClientOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (options.Endpoint is null)
        {
            throw new ArgumentException("Endpoint must be specified.", nameof(options));
        }

        if (options.Transport == MealServiceTransport.Grpc)
        {
            GrpcChannel channel = GrpcChannel.ForAddress(options.Endpoint);
            return new MealServiceClient(new GrpcMealServiceTransport(channel), channel);
        }

        HttpClient httpClient = new();
        return new MealServiceClient(new HttpMealServiceTransport(httpClient, options), httpClient);
    }

    public Task<IReadOnlyList<Dish>> GetDishesAsync(CancellationToken cancellationToken = default)
    {
        return _transport.GetDishesAsync(cancellationToken);
    }

    public Task<MealServiceResult> SendOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        return _transport.SendOrderAsync(order, cancellationToken);
    }

    public void Dispose()
    {
        _ownedResource?.Dispose();
    }
}
