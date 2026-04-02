using QueryLib.Query;
using QueryLib.Response;
using QueryLib.Models;
using QueryLib.Client.http;
using QueryLib.Client.gRPC;

namespace QueryLib.UseCases;

public class CommandQuerySend : ICommandQuerySend
{
    private readonly IHttpClientHandler _clientHandler;

    private readonly IgRPCClientHandler _rPCClientHandler;

    public CommandQuerySend(IHttpClientHandler clientHandler, IgRPCClientHandler rPCClientHandler)
    {
        _clientHandler = clientHandler;
        _rPCClientHandler = rPCClientHandler;
    }

    public async Task<CommandQueryResponse> GetMenuHttpAsync(CommandQuery? command, CancellationToken token)
    {
        if (command is null)
        {
            var parameters = new Dictionary<string, object>()
            {
                {"WithPrice", true }
            };

            command = new CommandQuery()
            {
                Command = "GetMenu",
                CommandParameters = parameters
            };
        }

        var response = await _clientHandler.SendCommandAsync(command, token);

        return response;
    }

    public async Task<Sms.Test.GetMenuResponse> GetMenuGrpcAsync(bool refreshCache, CancellationToken token)
    {
        var request = new Google.Protobuf.WellKnownTypes.BoolValue { Value = refreshCache };

        return await _rPCClientHandler.GetMenuGrpcAsync(request.Value, token);
    }

    public async Task<CommandQueryResponse> SendOrderHttpAsync(CommandQuery command, CancellationToken token)
    {
        if (command is null)
        {
            var menuItems = new List<Order>()
            {
                new () { Id = "5979224", Quantity = 1 },
                new () { Id = "9084246", Quantity = 0.408f },
            };

            var parameters = new Dictionary<string, object>()
            {
                {"OrderId", "62137983-1117-4D10-87C1-EF40A4348250" },
                {"MenuItems", menuItems }
            };

            command = new CommandQuery()
            {
                Command = "SendOrder",
                CommandParameters = parameters
            };
        }
        
        var response = await _clientHandler.SendCommandAsync(command, token);

        return response;
    }

    public async Task<Sms.Test.SendOrderResponse> SendOrderGrpcAsync(Sms.Test.Order order, CancellationToken token)
    {
        return await _rPCClientHandler.SendOrderGrpcAsync(order, token);
    }
}
