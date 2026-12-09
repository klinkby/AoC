using System.Drawing;

namespace Klinkby.AoC2026;

/// <summary>
///     Day 9: Peaceful Parlor
/// </summary>
public sealed class Day09
{
    private const char Pipe = '+'; // neighbor points back at us
    private const char Wall = '#'; // edge, '#' or neighbor pointing elsewhere

    [Theory, InlineData(7906983895L)]
    public void Puzzle1(long expected)
    {
        using var reader = EmbeddedResource.day09_txt.GetReader();
        var grid = Parse(reader);
        Reroute(grid);
        long time = grid
            .AsValueEnumerable()
            .Select((line, y) => line
                .AsValueEnumerable()
                .Select((ch, x) => (1L + y + x * 1000L) * Time(ch))
                .Sum())
            .Sum();
        
        Assert.Equal(expected, time);
    }
    
    private static int Time(char ch) => ch switch
    {
        '|' => 2,
        '-' => 3,
        'F' => 5,
        '7' => 7,
        'L' => 11,
        'J' => 13,
        _ => 0,
    };

    private static void Reroute(ReadOnlySpan<char[]> grid)
    {
        Size up = new(0, -1);
        Size down = new(0, 1);
        Size left = new(-1, 0);
        Size right = new(1, 0);
        Point invalid = new(-1, -1);
        int changed = 1;
        List<Point> undetermined = grid
            .AsValueEnumerable()
            .SelectMany((line, y) => line.Select((ch, x) => ch == '.' ? new Point(x, y) : invalid))
            .Where(p => p != invalid)
            .ToList();
        while (changed != 0)
        {
            changed = 0;
            for(int i = undetermined.Count - 1; i >= 0; i--)
            {
                var p = undetermined[i];
                // connect two linking neighbors, or the remaining two when the other two are blocked
                char ch = (Link(grid[p + left], "-FL"), Link(grid[p + right], "-J7"),
                        Link(grid[p + up], "|7F"), Link(grid[p + down], "|LJ")) switch
                    {
                        (Pipe, _, Pipe, _) or (not Wall, Wall, not Wall, Wall) => 'J',
                        (_, Pipe, Pipe, _) or (Wall, not Wall, not Wall, Wall) => 'L',
                        (_, Pipe, _, Pipe) or (Wall, not Wall, Wall, not Wall) => 'F',
                        (Pipe, _, _, Pipe) or (not Wall, Wall, Wall, not Wall) => '7',
                        (Pipe, Pipe, _, _) or (not Wall, not Wall, Wall, Wall) => '-',
                        (_, _, Pipe, Pipe) or (Wall, Wall, not Wall, not Wall) => '|',
                        _ => '.'
                    };
                if (ch == '.') continue;
                grid[p] = ch;
                changed++;
                undetermined.RemoveAt(i);
            }
        }
    }
    
    private static char Link(char neighbor, string connecting) => neighbor switch
    {
        '.' => '.',
        _ when connecting.Contains(neighbor, StringComparison.Ordinal) => Pipe,
        _ => Wall
    };
    
    private static ReadOnlySpan<char[]> Parse(TextReader input)
    {
        var result = new List<char[]>();
        while(input.ReadLine() is { } line)
        {
            result.Add([.. line]);
        }

        return result.ToArray();
    }
    
    // private static string Format(ReadOnlySpan<char[]> grid)
    // {
    //     StringBuilder sb = new();
    //     foreach (var line in grid)
    //     {
    //         sb.AppendLine(new string(line));
    //     }
    //     return sb.ToString().TrimEnd();
    // }
}

file static class GridExtensions
{
    extension(ReadOnlySpan<char[]> grid)
    {
        // yay! indexer extension: blocking for points outside the grid
        public char this[Point p]
        {
            get =>
                p.Y >= 0 && p.Y < grid.Length
                         && p.X >= 0 && p.X < grid[p.Y].Length
                    ? grid[p.Y][p.X]
                    : '#';
            set => grid[p.Y][p.X] = value;
        }
    }
}
