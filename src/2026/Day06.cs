using System.Runtime.InteropServices;

namespace Klinkby.AoC2026;

/// <summary>
///     Day 6: Obscured Airfield
/// </summary>
public sealed class Day06
{
    [Theory, InlineData(1142)]
    public void Puzzle1(int expected)
    {
        var map = MapConnections();
        var edgeDistances = map
            .AsValueEnumerable()
            .Where(x => x.Value.Count <= 2)
            .Select(edge => Distances(map, edge.Key))
            .ToList();
        // middle is the node with the smallest max BFS distance to all edge nodes
        var middle = map.Keys
            .AsValueEnumerable()
            .MinBy(node => edgeDistances
                .AsValueEnumerable()
                .Max(d => d[node]));
        
        Assert.Equal(expected, middle); 
    }

    // breath-first again... get distance to every reachable node
    private static Dictionary<int, int> Distances(Dictionary<int, Stack<int>> map, int start)
    {
        Dictionary<int, int> distances = new(map.Count) { [start] = 0 };
        Queue<int> queue = new();
        queue.Enqueue(start);
        while (queue.TryDequeue(out var current))
        {
            var next = distances[current] + 1;
            var neighbors = map[current]
                .AsValueEnumerable()
                .Where(neighbor => distances.TryAdd(neighbor, next));
            foreach (int neighbor in neighbors)
            {
                queue.Enqueue(neighbor);
            }
        }

        return distances;
    }

    private static Dictionary<int, Stack<int>> MapConnections()
    {
        Dictionary<int, Stack<int>> map = new();
        using var stream = EmbeddedResource.day06_txt.GetStream();
        var lines = stream.Enumerate(stackalloc byte[128]);
        foreach (var line in lines)
        {
            var span = line.Span;
            var parts = span.SplitAny('-', ',');
            parts.MoveNext();
            var from = int.Parse(span[parts.Current], CultureInfo.InvariantCulture);
            while (parts.MoveNext())
            {
                var to = int.Parse(span[parts.Current], CultureInfo.InvariantCulture);
                map.GetOrAdd(from).Push(to);
                map.GetOrAdd(to).Push(from);
            }
        }

        return map;
    }
}

internal static class DictionaryExtensions
{
    extension(Dictionary<int, Stack<int>> map)
    {
        public Stack<int> GetOrAdd(int key) =>
            CollectionsMarshal.GetValueRefOrAddDefault(map, key, out _) ??= new();
    }
}