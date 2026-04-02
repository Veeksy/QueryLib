using Sms.Test;
using static Sms.Test.SmsTestService;

namespace QueryLib.Client.gRPC;

public class gRPCClientHandler : IgRPCClientHandler
{
    private readonly SmsTestServiceClient _client;

    public gRPCClientHandler(SmsTestServiceClient client)
    {
        _client = client;
    }

    public async Task<GetMenuResponse> GetMenuGrpcAsync(bool refreshCache, CancellationToken token)
    {
        try
        {
            var request = new Google.Protobuf.WellKnownTypes.BoolValue
            {
                Value = refreshCache
            };

            var response = await _client.GetMenuAsync(request, cancellationToken: token);
            return response;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public async Task<SendOrderResponse> SendOrderGrpcAsync(Order order, CancellationToken token)
    {
        try
        {
            var response = await _client.SendOrderAsync(order, cancellationToken: token);
            return response;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
