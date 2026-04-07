using QueryLib.Query;
using QueryLib.Response;

namespace QueryLib.Client.http;

public interface IMyHttpClientHandler
{
    public Task<CommandQueryResponse<T>> SendCommandAsync<T>(CommandQuery commandQuery, CancellationToken token) where T : class;
}
