using System.Drawing;

namespace Klinkby.AoC2026;

/// <summary>
///     Day 10: Icy Expanse
/// </summary>
public sealed class Day10
{
    private const char Robot = '@';
    private const char Shelter = 'S';
    internal const char Wall = '#';
    private static readonly Size[] Directions = [new(0, -1), new(1, 0), new(0, 1), new(-1, 0)];

    [Theory, InlineData(39009484800L)]
    public void Puzzle1(long expected)
    {
        using var reader = EmbeddedResource.day10_txt.GetReader();
        long sum = 1L;
        while (reader.Peek() >= 0)
            sum *= SumOfShortestPaths(reader);

        Assert.Equal(expected, sum);
    }

    private static int SumOfShortestPaths(TextReader reader)
    {
        var grid = Parse(reader);
        var robots = Find(grid, Robot);
        var shelters = Find(grid, Shelter);
        var walls = Find(grid, Wall).ToHashSet();
        int sum = 0;
        foreach(var robot in robots.AsValueEnumerable())
        {
            var shelter = shelters.AsValueEnumerable().First(s => s.X > robot.X);
            sum += Dijkstra(robot, shelter, p => Directions
                       .AsValueEnumerable()
                       .Select(d => p + d)
                       .Where(next => !walls.Contains(next))
                       .Select(next => (next, 1)))
                   ?? throw new InvalidOperationException($"No route from {robot} to {shelter}");
        }

        return sum;
    }

    private static List<Point> Find(ReadOnlySpan<char[]> grid, char symbol)
    {
        List<Point> found = [];
        for(var y = 0; y < grid.Length; y++)
        {
            for(var x = 0; x < grid[y].Length; x++)
            {
                var p = new Point(x, y);
                if(grid[p] == symbol)
                    found.Add(p);
            }
        }

        return found;
    }

    private static ReadOnlySpan<char[]> Parse(TextReader input)
    {
        var result = new List<char[]>();
        while(input.ReadLine() is { Length: > 0 } line)
            result.Add([.. line]);

        return result.ToArray();
    }
    
    private static int? Dijkstra<TEnumerator>(
        Point start, Point goal, Func<Point, ValueEnumerable<TEnumerator, (Point, int)>> edges)
        where TEnumerator : struct, IValueEnumerator<(Point, int)>, allows ref struct
    {
        HashSet<Point> visited = [];
        PriorityQueue<Point, int> queue = new([(start, 0)]);
        while (queue.TryDequeue(out var point, out var cost))
        {
            if (point == goal) return cost;
            if (!visited.Add(point)) continue;
            foreach (var (next, step) in edges(point))
                queue.Enqueue(next, cost + step);
        }

        return null;
    }
}

file static class GridExtensions
{
    extension(ReadOnlySpan<char[]> grid)
    {
        // yay! indexer extension: blocking for points outside the grid
        public char this[Point p] =>
            p.Y >= 0 && p.Y < grid.Length
                     && p.X >= 0 && p.X < grid[p.Y].Length
                ? grid[p.Y][p.X]
                : Day10.Wall;
    }
}
