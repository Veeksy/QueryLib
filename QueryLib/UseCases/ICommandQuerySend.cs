using QueryLib.Query;
using QueryLib.Response;
using Sms.Test;

namespace QueryLib.UseCases;

public interface ICommandQuerySend
{
    // http
    public Task<CommandQueryResponse> GetMenuHttpAsync(CommandQuery command, CancellationToken token);
    public Task<CommandQueryResponse> SendOrderHttpAsync(CommandQuery command, CancellationToken token);
    
    // gRPC
    public Task<GetMenuResponse> GetMenuGrpcAsync(bool refreshCache, CancellationToken token);
    public Task<SendOrderResponse> SendOrderGrpcAsync(Order order, CancellationToken token);

}
