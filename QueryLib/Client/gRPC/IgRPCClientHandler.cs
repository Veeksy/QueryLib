using Sms.Test;

namespace QueryLib.Client.gRPC;

public interface IgRPCClientHandler
{
    Task<GetMenuResponse> GetMenuGrpcAsync(bool refreshCache, CancellationToken token);
    Task<SendOrderResponse> SendOrderGrpcAsync(Order order, CancellationToken token);
}
