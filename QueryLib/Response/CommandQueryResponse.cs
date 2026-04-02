using QueryLib.Models;

namespace QueryLib.Response;

public class CommandQueryResponse
{
    public string Command { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public Data? Data { get; set; }
}

public class Data
{
    public List<Dish>? MenuItems { get; set; }
}
