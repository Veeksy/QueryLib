namespace ConsoleApp.Domain;

public sealed record Dish
{
    public required string Id { get; init; }
    public string Article { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public bool IsWeighted { get; init; }
    public string FullPath { get; init; } = string.Empty;
    public List<string>? Barcodes { get; init; }
}
