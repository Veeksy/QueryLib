using QueryLib.Query;
using QueryLib.Response;

namespace QueryLib.Client.http;

public interface IHttpClientHandler
{
    public Task<CommandQueryResponse> SendCommandAsync(CommandQuery commandQuery, CancellationToken token);
}
