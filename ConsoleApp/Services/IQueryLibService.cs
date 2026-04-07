using ConsoleApp.Domain;
using QueryLib.Query;
using QueryLib.Response;

namespace ConsoleApp.Services;

public interface IQueryLibService 
{
    public Task<CommandQueryResponse<Dish>> GetMenu(CommandQuery command, CancellationToken token);
    public Task<CommandQueryResponse<Order>> SendOrder(Dictionary<string, int> order, CancellationToken token);
}
