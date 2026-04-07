using ConsoleApp.Database;
using ConsoleApp.Domain;
using Microsoft.Extensions.Logging;
using QueryLib.Query;
using QueryLib.Response;
using QueryLib.UseCases;

namespace ConsoleApp.Services;

public class QueryLibService : IQueryLibService
{
    private readonly ApplicationDbContext _context;

    private readonly ICommandQuerySend _commandQuery;
    private readonly ILogger<QueryLibService> _logger;

    public QueryLibService(ApplicationDbContext context, ICommandQuerySend commandQuery, ILogger<QueryLibService> logger)
    {
        _context = context;

        _commandQuery = commandQuery;
        _logger = logger;
    }

    public async Task<CommandQueryResponse<Dish>> GetMenu(CommandQuery command, CancellationToken token)
    {
        var menuList = await _commandQuery.GetMenuHttpAsync<Dish>(command, token);

        if (menuList.Success)
        {
            if (menuList.Data?.MenuItems is not null)
            {
                foreach (var item in menuList.Data.MenuItems)
                {
                    Console.WriteLine($"{item.Name} - {item.Article} - {item.Price}");
                }

                try
                {
                    _context.AddRange(menuList.Data.MenuItems);

                    await _context.SaveChangesAsync(token);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Эти блюда уже существуют");
                }
            }
            else
                Console.WriteLine("Блюд в меню не найдено");
        }

        return menuList;
    }

    public async Task<CommandQueryResponse<Order>> SendOrder(Dictionary<string, int> order, CancellationToken token)
    {
        var orderList = new List<Order>();

        foreach (var item in order)
        {
            orderList.Add(new Order()
            {
                Id = item.Key,
                Quantity = item.Value
            });
        }

        var parameters = new Dictionary<string, object>()
        {
            {"OrderId", $"{Guid.NewGuid()}" },
            {"MenuItems", orderList }
        };

        var command = new CommandQuery()
        {
            Command = "SendOrder",
            CommandParameters = parameters
        };

        return await _commandQuery.SendOrderHttpAsync<Order>(command, token);
    }
}
