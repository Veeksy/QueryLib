using QueryLib.Query;
using QueryLib.Response;
using QueryLib.Client.http;
using QueryLib.Client.gRPC;

namespace QueryLib.UseCases;

public class CommandQuerySend : ICommandQuerySend
{
    private readonly IMyHttpClientHandler _clientHandler;

    private readonly IgRPCClientHandler _rPCClientHandler;

    public CommandQuerySend(IMyHttpClientHandler clientHandler, IgRPCClientHandler rPCClientHandler)
    {
        _clientHandler = clientHandler;
        _rPCClientHandler = rPCClientHandler;
    }

    public async Task<CommandQueryResponse<T>> GetMenuHttpAsync<T>(CommandQuery command, CancellationToken token) where T : class
    {
        var response = await _clientHandler.SendCommandAsync<T>(command, token);

        return response;
    }

    public async Task<Sms.Test.GetMenuResponse> GetMenuGrpcAsync(bool refreshCache, CancellationToken token)
    {
        var request = new Google.Protobuf.WellKnownTypes.BoolValue { Value = refreshCache };

        return await _rPCClientHandler.GetMenuGrpcAsync(request.Value, token);
    }

    public async Task<CommandQueryResponse<T>> SendOrderHttpAsync<T>(CommandQuery command, CancellationToken token) where T : class
    {
        var response = await _clientHandler.SendCommandAsync<T>(command, token);

        return response;
    }

    public async Task<Sms.Test.SendOrderResponse> SendOrderGrpcAsync(Sms.Test.Order order, CancellationToken token)
    {
        return await _rPCClientHandler.SendOrderGrpcAsync(order, token);
    }
}
