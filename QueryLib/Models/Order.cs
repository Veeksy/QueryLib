namespace QueryLib.Models;

internal sealed record Order
{
    internal required string Id { get; init; }
    internal float Quantity { get; init; }
}
