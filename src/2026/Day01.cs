namespace Klinkby.AoC2026;

/// <summary>
///     Day 1: Dusty Shed
/// </summary>
public sealed class Day01
{
    private const int Top = 3;
    
    [Theory, InlineData(687028804)]
    public void Puzzle1(long expected)
    {
        var product = MultiplyTopOrderedCreates(-1);

        Assert.Equal(expected, product);
    }

    [Theory, InlineData(312967830)]
    public void Puzzle2(long expected)
    {
        long product = MultiplyTopOrderedCreates(1);

        Assert.Equal(expected, product);
    }
    
    private static long MultiplyTopOrderedCreates(int direction)
    {
        using var stream = EmbeddedResource.day01_txt.GetStream();
        var product = stream.Enumerate<int>(stackalloc byte[256])
            .GroupBy(x => x)
            .Select(x => (Id: x.Key, Count: x.Count()))
            .OrderBy(x => direction * x.Count)
            .Take(Top)
            .Aggregate(1L, (acc, x) => acc * x.Id);
        
        return product;
    }
}