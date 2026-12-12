using System.Drawing;

namespace Klinkby.AoC2026;

/// <summary>
///     Day 12: Unfathomable Workshop
/// </summary>
public sealed class Day12
{
    private static readonly Size[] Directions = [new(0, -1), new(1, 0), new(0, 1), new(-1, 0)];

    [Theory, InlineData('T', 10, 960252079582618L)]
    public void Puzzle1(char start, int depth, long expected)
    {
        using var input = EmbeddedResource.day12_txt.GetStream();
        var rooms = Parse(input);
        var tables = rooms.ToDictionary(kv => kv.Key, kv => BaseDoorTable(kv.Value));
        for (var level = 2; level <= depth; level++)
        {
            var childTables = tables;
            tables = rooms.ToDictionary(kv => kv.Key, kv => UpperDoorTable(kv.Value, childTables));
        }

        var right = rooms[start].Size.Width - 1;
        var actual = tables[start]
            .AsValueEnumerable()
            .Where(door => door.Key.X == 0)
            .SelectMany(door => door.Value)
            .Where(reach => reach.To.X == right)
            .Select(reach => reach.Distance)
            .DefaultIfEmpty(long.MaxValue)
            .Min();

        Assert.Equal(expected, actual);
    }
    
    // and Day10 returns...
    private static long? Dijkstra<TNode, TEnumerator>(
        TNode start, TNode goal, Func<TNode, ValueEnumerable<TEnumerator, (TNode, long)>> edges)
        where TNode : notnull
        where TEnumerator : struct, IValueEnumerator<(TNode, long)>, allows ref struct
    {
        var comparer = EqualityComparer<TNode>.Default;
        HashSet<TNode> visited = [];
        PriorityQueue<TNode, long> queue = new([(start, 0L)]);
        while (queue.TryDequeue(out var point, out var cost))
        {
            if (comparer.Equals(point, goal)) return cost;
            if (!visited.Add(point)) continue;
            foreach (var (next, step) in edges(point))
                queue.Enqueue(next, cost + step);
        }

        return null;
    }

    /// map of doors in a room to reachable doors with shortest distance
    private static Dictionary<Point, (Point To, long Distance)[]> BaseDoorTable(Room room)
    {
        var size = room.Size;
        var edges = (Point cell) => Directions
            .AsValueEnumerable()
            .Select(step => cell + step)
            .Where(next => next.Within(size) && !room.IsWall(next))
            .Select(next => (next, 1L));
        var doors = room.EdgeCells.Where(door => !room.IsWall(door)).ToArray();
        var getDistance = (Point from, Point to) => Dijkstra(from, to, edges);
        return Tabulate(doors, getDistance);
    }

    /// map of doors in a room *one level up* to reachable doors with shortest distance
    private static Dictionary<Point, (Point To, long Distance)[]> UpperDoorTable(
        Room room, Dictionary<char, Dictionary<Point, (Point To, long Distance)[]>> childTables)
    {
        var isDoor = (ChildDoor at) => childTables[room.ChildName(at.Child)].ContainsKey(at.Door);
        var size = room.Size;
        var edges = (ChildDoor at) => GetEdges(at).AsValueEnumerable();
        // door p of the room is door p of the child at p
        var doors = room.EdgeCells.Where(door => isDoor(new ChildDoor(door, door))).ToArray();
        var getDistance = (Point from, Point to) => Dijkstra(new ChildDoor(from, from), new ChildDoor(to, to), edges);
        return Tabulate(doors, getDistance);

        IEnumerable<(ChildDoor, long)> GetEdges(ChildDoor at)
        {
            foreach (var (to, distance) in childTables[room.ChildName(at.Child)][at.Door])
                yield return (at with { Door = to }, distance); // across the child
            foreach (var step in Directions)
            {
                var outside = at.Door + step;
                ChildDoor next = new(at.Child + step, outside.Wrap(size));
                if (!outside.Within(size) && next.Child.Within(size) && isDoor(next))
                    yield return (next, 1L); // into the neighbouring child
            }
        }
    }
    
    // map of doors to reachable doors and the distance
    private static Dictionary<Point, (Point To, long Distance)[]> Tabulate(
        Point[] doors, Func<Point, Point, long?> distance)
        => doors.ToDictionary(from => from, from => doors
            .AsValueEnumerable()
            .Select(to => (To: to, Distance: distance(from, to)))
            .Where(reach => reach.Distance.HasValue)
            .Select(reach => (reach.To, reach.Distance!.Value))
            .ToArray());
    
    // get a map of name to room
    private static Dictionary<char, Room> Parse(Stream input)
    {
        Dictionary<char, Room> rooms = new();
        char name = '\0';
        List<string> recursive = new(20);
        List<BitArray> mundane = new(20);
        foreach(var line in input.Enumerate(stackalloc byte[48]))
        {
            switch (line.Span)
            {
                case ['R', 'o', 'o', 'm', ' ', '"', var r, ..]:
                    name = r;
                    break;
                case ['#' or '.', ..]:
                    mundane.Add(new BitArray([.. line.AsValueEnumerable().Select(c => c == '#')]));
                    break;
                case { Length: 0 }:
                    if (mundane.Count == 0) continue;
                    rooms.Add(name, new Room(recursive.ToArray(), mundane.ToArray()));
                    recursive.Clear();
                    mundane.Clear();
                    break;
                default:
                    recursive.Add(new string(line.Span));
                    break;
            }
        }
        rooms.Add(name, new Room(recursive.ToArray(), mundane.ToArray()));

        return rooms;
    }

    // a room with recursive layout and mundane walls
    private readonly record struct Room(string[] Recursive, BitArray[] Mundane)
    {
        public Size Size { get; } = new(Mundane[0].Length, Mundane.Length);

        public bool IsWall(Point p) =>
            p.Within(Size) ? Mundane[p.Y][p.X] : throw new ArgumentOutOfRangeException(nameof(p), p.ToString());

        public char ChildName(Point p) =>
            p.Within(Size) ? Recursive[p.Y][p.X] : throw new ArgumentOutOfRangeException(nameof(p), p.ToString());
        
        // positions on the outer edge of a room
        public IEnumerable<Point> EdgeCells
        {
            get 
            {
                for (var x = 0; x < Size.Width; x++)
                {
                    yield return new Point(x, 0);
                    yield return new Point(x, Size.Height - 1);
                }

                for (var y = 1; y < Size.Height - 1; y++)
                {
                    yield return new Point(0, y);
                    yield return new Point(Size.Width - 1, y);
                }
            }
        }
    }

    // Door of the child room at Child in its parent's layout
    private readonly record struct ChildDoor(Point Child, Point Door);
}
