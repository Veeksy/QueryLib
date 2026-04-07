using QueryLib.Query;
using QueryLib.Response;
using Sms.Test;

namespace QueryLib.UseCases;

public interface ICommandQuerySend 
{
    // http
    public Task<CommandQueryResponse<T>> GetMenuHttpAsync<T>(CommandQuery command, CancellationToken token) where T : class;
    public Task<CommandQueryResponse<T>> SendOrderHttpAsync<T>(CommandQuery command, CancellationToken token) where T : class;
    
    // gRPC
    public Task<GetMenuResponse> GetMenuGrpcAsync(bool refreshCache, CancellationToken token);
    public Task<SendOrderResponse> SendOrderGrpcAsync(Order order, CancellationToken token);

}
