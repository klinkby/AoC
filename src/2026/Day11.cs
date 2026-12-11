namespace Klinkby.AoC2026;

/// <summary>
///     Day 11: Sprawling Warehouse
/// </summary>
public sealed class Day11
{
    // word:  0   1  2   3  4    5  6   7    8
    //       "acc = acc +  N   [if acc <|>  T]"
    //       "acc = N   -  acc [if acc <|>  T]"
    private const int Lhs = 2, Operator = 3, Rhs = 4, Cmp = 7, Limit = 8, MaxWords = Limit + 1;

    [Theory, InlineData(2026L, 20182272L)]
    public void Puzzle1(long acc, long expected)
    {
        using var reader = EmbeddedResource.day11_txt.GetReader();
        while (reader.ReadLine() is { } line)
        {
            acc = Apply(line, acc);
        }

        Assert.Equal(expected, acc);
    }

    private static long Apply(ReadOnlySpan<char> s, long acc)
    {
        Span<Range> words = stackalloc Range[MaxWords];
        var conditional = s.Split(words, ' ') == MaxWords;
        var add = s[words[Operator]] is "+";
        var n = long.Parse(s[words[add ? Rhs : Lhs]], CultureInfo.InvariantCulture);
        var applies = !conditional || s[words[Cmp]] switch
        {
            ">" => acc > long.Parse(s[words[Limit]], CultureInfo.InvariantCulture),
            _ => acc < long.Parse(s[words[Limit]], CultureInfo.InvariantCulture),
        };
        return (applies, add) switch
        {
            (false, _) => acc,
            (true, true) => acc + n,
            (true, false) => n - acc,
        };
    }
}
