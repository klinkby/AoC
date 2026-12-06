using System.Drawing;

namespace Klinkby.AoC2026;

/// <summary>
///     Day 3: Foggy Forest
/// </summary>
public sealed class Day03
{
    [Theory, InlineData(336)]
    public void Puzzle1(long expected)
    {
        var squares = CountSquares(tilted: false);
        Assert.Equal(expected, squares);
    }

    [Theory, InlineData(1548)]
    public void Puzzle2(long expected)
    {
        var squares = CountSquares(tilted: true);
        Assert.Equal(expected, squares);
    }

    private static int CountSquares(bool tilted)
    {
        List<BitArray> grid = [with(capacity: 142)];
        var squares = 0;
        using var stream = EmbeddedResource.day03_txt.GetStream();
        foreach (var memory in stream.Enumerate(stackalloc byte[grid.Capacity]))
        {
            var line = memory.Span;
            var row = new BitArray(line.Length);
            grid.Add(row);
            for (var x = 0; x < line.Length; x++)
            {
                if (line[x] != '#') continue;
                row[x] = true;
                squares += CountSquares(grid, new(x, grid.Count - 1), tilted);
            }
        }

        return squares;
    }

    private static int CountSquares(List<BitArray> grid, Point p, bool tilted)
    {
        var count = 0;
        for (var a = 1; a <= p.Y; a++)
        {
            for (var b = 0; b <= (tilted ? p.Y - a : 0); b++)
            {
                var side = new Size(-a, -b);
                var normal = new Size(b, -a);
                if (   grid[p + side] 
                    && grid[p + normal]
                    && grid[p + side + normal]) count++;
            }
        }

        return count;
    }
}

internal static class GridExtensions
{
    extension(List<BitArray> grid)
    {
        // yay! indexer extension: false for points outside the grid
        public bool this[Point p] =>
               p.Y >= 0 && p.Y < grid.Count 
            && p.X >= 0 && p.X < grid[p.Y].Length 
            && grid[p.Y][p.X];
    }
}
