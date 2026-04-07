namespace QueryLib.Response;

public class CommandQueryResponse<T> where T : class
{
    public string Command { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public Data<T>? Data { get; set; }
}

public class Data<T> where T : class
{
    public List<T>? MenuItems { get; set; } 
}
