namespace Klinkby.AoC2026;

/// <summary>
///     Day 2: Fulminating Farmland
/// </summary>
public sealed class Day02
{
    private const string Route = "roygbv";
    private const char Start = 'r';

    private readonly string _program = Start + EmbeddedResource.day02_txt.GetReader().ReadLine();
    
    [Theory, InlineData(3582)]
    public void Puzzle1(long expected)
    {
        List<int> indices = GetIndices(_program);
        var sum = SumDistance(indices);
        
        Assert.Equal(expected, sum);
    }
    
    [Theory, InlineData(5695)]
    public void Puzzle2(long expected)
    {
        List<int> indices = GetIndices(_program);

        indices.Sort((x, y) => y - x);

        var sum = SumDistance(indices);

        Assert.Equal(expected, sum);
    }
    
    private static List<int> GetIndices(ReadOnlySpan<char> program) => 
        [
            with(capacity: program.Length),
            ..program
                .AsValueEnumerable()
                .Select(ch => Route.IndexOf(ch, StringComparison.Ordinal))
        ];

    private static int SumDistance(List<int> indices) =>
        indices
            .AsValueEnumerable()
            .Zip(indices.AsValueEnumerable().Skip(1), Distance)
            .Sum();

    private static int Distance(int from, int to) =>
        (to > from ? to - from : to - from + Route.Length);
}