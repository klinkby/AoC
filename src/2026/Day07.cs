using System.Drawing;

namespace Klinkby.AoC2026;

/// <summary>
///     Day 7: Lava Flows
/// </summary>
public sealed class Day07
{
    [Theory, InlineData("17147,16737")]
    public void Puzzle1(string expected)
    {
        var map = ParseInstructions();
        var position = Instruction.Resolve(map["SHOVEL"], map);
        
        Assert.Equal(expected, $"{position.X},{position.Y}");
    }

    private static Dictionary<string, Instruction> ParseInstructions()
    {
        using var reader = EmbeddedResource.day07_txt.GetReader();
        Dictionary<string, Instruction> map = [with(capacity: 800)];
        while (reader.ReadLine() is {} line)
        {
            var (name, instruction) = Instruction.Parse(line);
            map[name] = instruction;
        }

        return map;
    }

    private union Instruction(At, From, Between)
    {
        public static (string Name, Instruction) Parse(string text) => text.Split(' ') switch
        {
            [var n, "is", "at", var p] => (n, new At(Point.From(p))),
            [var n, "is", var delta, "from", var a] => (n, new From(a, (Size)Point.From(delta))),
            [var n, "is", "between", var a, "and", var b] => (n, new Between(a, b)),
            _ => throw new FormatException($"Unknown instruction: {text}"),
        };

        public static Point Resolve(Instruction instruction, Dictionary<string, Instruction> map) => instruction switch
        {
            At(var p) => p,
            From(var a, var s) => Resolve(map[a], map) + s,
            Between(var a, var b) => Resolve(map[a], map).Midpoint(Resolve(map[b], map))
        };
    }

    private record struct At(Point P);
    private record struct From(string A, Size S);
    private record struct Between(string A, string B);
}

file static class PointExtensions
{
    extension(Point a)
    {
        public Point Midpoint(Point b) => new((a.X + b.X) / 2, (a.Y + b.Y) / 2);
    }

    extension(Point) // yay! static extension
    {
        public static Point From(ReadOnlySpan<char> text) => text.IndexOf(',') is var i and >= 0
            ? new(int.Parse(text[..i], CultureInfo.InvariantCulture), int.Parse(text[(i + 1)..], CultureInfo.InvariantCulture))
            : throw new FormatException($"Expected X,Y: {text}");
    }
}
