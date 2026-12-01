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
        var product = MultipleTopOrderedCreates(-1);

        Assert.Equal(expected, product);
    }

    [Theory, InlineData(312967830)]
    public void Puzzle2(long expected)
    {
        long product = MultipleTopOrderedCreates(1);

        Assert.Equal(expected, product);
    }
    
    private static long MultipleTopOrderedCreates(int direction)
    {
        List<long> containers = new();

        using (Stream stream = EmbeddedResource.day01_txt.GetStream())
        {
            foreach (ReadOnlySpan<char> line in stream.ReadSplit('\n'))
            {
                int id = int.Parse(line, CultureInfo.InvariantCulture);
                containers.Add(id);
            }
        }
        
        var product = containers
            .AsValueEnumerable()
            .GroupBy(x => x)
            .Select(x => (Id: x.Key, Count: x.Count()))
            .OrderBy(x => direction * x.Count)
            .Take(Top)
            .Aggregate((long)1, (acc, x) => acc * x.Id);
        
        return product;
    }
}