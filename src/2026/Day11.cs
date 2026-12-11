namespace Klinkby.AoC2026;

/// <summary>
///     Day 11: Sprawling Warehouse
/// </summary>
public sealed class Day11
{
    [Theory, InlineData(2026L, 20182272L)]
    public void Puzzle1(long acc, long expected)
    {
        using var reader = EmbeddedResource.day11_txt.GetReader();
        while (reader.ReadLine() is { } line)
        {
            var op = Op.Parse(line);
            acc = Op.Apply(op, acc);
        }

        Assert.Equal(expected, acc);
    }

    private union Op(OpAdd, OpSub, OpAddGt, OpAddLt, OpSubGt, OpSubLt)
    {
        // word:  0   1  2   3  4    5  6   7    8
        //       "acc = acc +  N   [if acc <|>  T]"
        //       "acc = N   -  acc [if acc <|>  T]"
        private const int Lhs = 2, Operator = 3, Rhs = 4, Cmp = 7, Limit = 8, MaxWords = Limit + 1;

        public static Op Parse(string line)
        {
            var s = line.AsSpan();
            Span<Range> words = stackalloc Range[MaxWords];
            var conditional = s.Split(words, ' ') == MaxWords;
            var add = s[words[Operator]] is "+";
            var n = long.Parse(s[words[add ? Rhs : Lhs]], CultureInfo.InvariantCulture);
            if (!conditional) return add switch
            {
                true => new OpAdd(n),
                false => new OpSub(n),
            };
            
            var cmpTo = long.Parse(s[words[Limit]], CultureInfo.InvariantCulture);
            var gt = s[words[Cmp]][0] == '>';
            return (add, gt) switch
            {
                (true, true) => new OpAddGt(n, cmpTo),
                (true, false) => new OpAddLt(n, cmpTo),
                (false, true) => new OpSubGt(n, cmpTo),
                (false, false) => new OpSubLt(n, cmpTo),
            };
        }

        public static long Apply(Op op, long acc) => op switch
        {
            OpAdd add => acc + add.Value,
            OpSub sub => sub.Value - acc,
            OpAddGt addGt => acc > addGt.Gt ? acc + addGt.Value : acc,
            OpAddLt addLt => acc < addLt.Lt ? acc + addLt.Value : acc,
            OpSubGt subGt => acc > subGt.Gt ? subGt.Value - acc : acc,
            OpSubLt subLt => acc < subLt.Lt ? subLt.Value - acc : acc,
        };
    }

    private record struct OpAdd(long Value);
    private record struct OpSub(long Value);
    private record struct OpAddGt(long Value, long Gt);
    private record struct OpAddLt(long Value, long Lt);
    private record struct OpSubGt(long Value, long Gt);
    private record struct OpSubLt(long Value, long Lt);
}
