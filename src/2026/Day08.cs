using System.Text;

namespace Klinkby.AoC2026;

/// <summary>
///     Day 8: Word Pass
/// </summary>
public sealed class Day08
{
    [Theory, InlineData("shjgrcqwhjqcshqc")]
    public void Puzzle1(string expected)
    {
        var (seed, start, length) = ParseInstructions();
        var pass = GetPassword(start, length, seed);
        Assert.Equal(expected, pass);
    }

    private static string GetPassword(int start, int length, string seed)
    {
        var end = start + length;
        StringBuilder extend = new(seed, 2 * end);
        for (var n = 0; extend.Length < end; n++)
        {
            for (var i = n + n; i >= n; i--)
                extend.Append(extend[i]);
        }
        return extend.ToString(start, length);
    }

    private (string seed, int start, int length) ParseInstructions()
    {
        using var reader = EmbeddedResource.day08_txt.GetReader();
        return (
            reader.ReadLine()!.Split(": ")[1],
            int.Parse(reader.ReadLine()!.Split(": ")[1], CultureInfo.InvariantCulture) - 1,
            int.Parse(reader.ReadLine()!.Split(": ")[1], CultureInfo.InvariantCulture)
        );
    }
}
