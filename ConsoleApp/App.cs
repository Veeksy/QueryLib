using ConsoleApp.Services;
using QueryLib.Query;

namespace ConsoleApp;

public class App
{

    private readonly IQueryLibService _queryLib;

    public App(IQueryLibService queryLib)
    {
        _queryLib = queryLib;
    }

    public async Task RunAsync(string[] args)
    {
        var parameters = new Dictionary<string, object>()
        {
                {"WithPrice", true }
            };

        var command = new CommandQuery()
        {
            Command = "GetMenu",
            CommandParameters = parameters
        };

        await _queryLib.GetMenu(command, CancellationToken.None);

        Console.WriteLine("\nВведите заказ в формате: Код1:Количество1;Код2:Количество2;...");

        var order = new Dictionary<string, int>();

        bool validInput = false;
        while (!validInput)
        {
            var newOrder = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newOrder))
            {
                Console.WriteLine("Ошибка: пустая строка. Повторите ввод.");
                continue;
            }

            var parsedItems = ParseOrderInput(newOrder);
            if (parsedItems == null)
            {
                Console.WriteLine("Ошибка формата. Повторите ввод.");
                continue;
            }

            bool allValid = true;

            if (allValid)
            {
                order = parsedItems;
                validInput = true;
            }
            else
            {
                Console.WriteLine("Повторите ввод заказа.");
            }

            var result = await _queryLib.SendOrder(order, CancellationToken.None);
            if (result.Success)
            {
                Console.WriteLine("УСПЕХ");
            }
            else
            {
                Console.WriteLine($"Ошибка: {result.ErrorMessage}");
            }
        }
        

        await Task.CompletedTask;
    }

    private static Dictionary<string, int>? ParseOrderInput(string input)
    {
        try
        {
            var dict = new Dictionary<string, int>();
            var pairs = input.Split(';', StringSplitOptions.RemoveEmptyEntries);
            foreach (var pair in pairs)
            {
                var parts = pair.Split(':');
                if (parts.Length != 2) return null;
                string code = parts[0].Trim();
                if (!int.TryParse(parts[1].Trim(), out int qty)) return null;
                dict[code] = qty;
            }
            return dict.Count == 0 ? null : dict;
        }
        catch
        {
            return null;
        }
    }

}
