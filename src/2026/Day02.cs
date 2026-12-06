namespace Klinkby.AoC2026;

/// <summary>
///     Day 2: Fulminating Farmland
/// </summary>
public sealed class Day02
{
    private const string Route = "roygbv";
    private const char Start = 'r';

    [Theory, InlineData(3582)]
    public void Puzzle1(long expected)
    {
        List<int> indices = GetIndices();
        var sum = SumDistance(indices);
        
        Assert.Equal(expected, sum);
    }
    
    [Theory, InlineData(5695)]
    public void Puzzle2(long expected)
    {
        List<int> indices = GetIndices();

        indices.Sort((x, y) => y - x);

        var sum = SumDistance(indices);

        Assert.Equal(expected, sum);
    }
    
    private static List<int> GetIndices()
    {
        List<int> indices = [with(capacity: 1000), Route.IndexOf(Start, StringComparison.Ordinal)];
        using var stream = EmbeddedResource.day02_txt.GetStream();
        var lines = stream.Enumerate(stackalloc byte[indices.Capacity]);
        foreach (var line in lines)
        foreach (var ch in line.Span)
            indices.Add(Route.IndexOf(ch, StringComparison.Ordinal));

        return indices;
    }

    private static int SumDistance(List<int> indices) =>
        indices
            .AsValueEnumerable()
            .Zip(indices.AsValueEnumerable().Skip(1), Distance)
            .Sum();

    private static int Distance(int from, int to) =>
        (to > from ? to - from : to - from + Route.Length);
}