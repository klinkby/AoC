namespace Klinkby.AoC2026;

/// <summary>
///     Day 4: Perilous Pier
/// </summary>
public sealed class Day04
{
    [Theory, InlineData(8029)]
    public void Puzzle1(int expected)
    {
        using var reader = EmbeddedResource.day04_txt.GetReader();
        int sum = 0;
        while (reader.ReadLine() is { } text)
            sum += MinPatternWidth(text);

        Assert.Equal(expected, sum);
    }
    
    [Theory, InlineData(1605)]
    public void Puzzle2(int expected)
    {
        using var reader = EmbeddedResource.day04_txt.GetReader();
        var text = reader.ReadToEnd().Replace("\n", "", StringComparison.Ordinal);
        var width = MinPatternWidth(text);

        Assert.Equal(expected, width);
    }

    private static int MinPatternWidth(ReadOnlySpan<char> text)
    {
        for (var w = 1; w < text.Length; w++)
            if (Fits(text, w)) return w;

        return text.Length;
    }

    // every position with the same k % width must hold one color/wildcard
    private static bool Fits(ReadOnlySpan<char> text, int width)
    {
        const char wc = '?';
        for (var i = 0; i < width; i++)
        {
            var known = wc;
            for (var k = i; k < text.Length; k += width)
            {
                var ch = text[k];
                if (ch == wc) continue;
                if (known == wc) known = ch; // first known color fills the slot
                else if (known != ch) return false;
            }
        }

        return true;
    }
}
