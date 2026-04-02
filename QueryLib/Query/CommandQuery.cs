namespace QueryLib.Query;

public class CommandQuery
{
    public required string Command { get; set; }
    public Dictionary<string, object>? CommandParameters { get; set; }
}
