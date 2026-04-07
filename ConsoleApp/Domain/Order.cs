namespace ConsoleApp.Domain;

public sealed record Order
{
    public required string Id { get; init; }
    public float Quantity { get; init; }
}
