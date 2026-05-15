using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;
using GrpcOrder = Sms.Test.Order;
using GrpcOrderItem = Sms.Test.OrderItem;
using GrpcGetMenuResponse = Sms.Test.GetMenuResponse;
using GrpcSendOrderResponse = Sms.Test.SendOrderResponse;
using GrpcServiceClient = Sms.Test.SmsTestService.SmsTestServiceClient;
using SmartMealService.Client.Models;

namespace SmartMealService.Client;

public sealed class GrpcMealServiceTransport : IMealServiceTransport
{
    private readonly GrpcServiceClient _client;

    public GrpcMealServiceTransport(GrpcChannel channel)
    {
        ArgumentNullException.ThrowIfNull(channel);
        _client = new GrpcServiceClient(channel);
    }

    public async Task<IReadOnlyList<Dish>> GetDishesAsync(CancellationToken cancellationToken = default)
    {
        GrpcGetMenuResponse response = await _client.GetMenuAsync(new BoolValue { Value = true }, cancellationToken: cancellationToken);

        if (!response.Success)
        {
            throw new MealServiceException(response.ErrorMessage);
        }

        return [.. response.MenuItems
            .Select(item => new Dish
            {
                Id = item.Id,
                Article = item.Article,
                Name = item.Name,
                Price = (decimal)item.Price,
                IsWeighted = item.IsWeighted,
                FullPath = item.FullPath,
                Barcodes = [.. item.Barcodes]
            })];
    }

    public async Task<MealServiceResult> SendOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);

        GrpcSendOrderResponse response = await _client.SendOrderAsync(MapOrder(order), cancellationToken: cancellationToken);

        return new MealServiceResult
        {
            Success = response.Success,
            ErrorMessage = response.ErrorMessage
        };
    }

    private static GrpcOrder MapOrder(Order order)
    {
        GrpcOrder grpcOrder = new()
        {
            Id = order.Id
        };

        grpcOrder.OrderItems.AddRange(order.OrderItems.Select(item => new GrpcOrderItem
        {
            Id = item.Id,
            Quantity = item.Quantity
        }));

        return grpcOrder;
    }
}
