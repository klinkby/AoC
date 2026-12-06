namespace Klinkby.AoC2026;

/// <summary>
///     Day 5: Rhythmic Factory
/// </summary>
public sealed class Day05
{
    [Theory, InlineData(28566)]
    public void Puzzle1(int expected)
    {
        var buttons = ParseButtons();
        Assert.Equal(expected, SumReachable(buttons, maxTurns: 3));
    }
    
    [Theory, InlineData(40567454)]
    public void Puzzle2(int expected)
    {
        var buttons = ParseButtons();
        Assert.Equal(expected, SumReachable(buttons, maxValue: 9999));
    }

    // Breath-first over distinct values
    private static int SumReachable(List<Button> buttons, int maxTurns = int.MaxValue, int maxValue = 1000)
    {
        BitArray seen = new (maxValue + 1);
        List<int> last = [0];
        var sum = 0;
        for (var turn = 0; turn < maxTurns && last.Count > 0; turn++)
        {
            // press every button on every value in last; collect unseen results into next
            List<int> next = [];
            foreach (var value in last)
            foreach (var button in buttons)
            {
                var result = button.Press(value);
                if (result > maxValue || seen[result]) continue;
                seen[result] = true;
                sum += result;
                next.Add(result);
            }

            last = next;
        }

        return sum;
    }

    // space-delimited "[token]"s; trim brackets and the trailing newline
    private static List<Button> ParseButtons()
    {
        List<Button> buttons = [];
        using var stream = EmbeddedResource.day05_txt.GetStream();
        var tokens = stream.Enumerate(stackalloc byte[16], ' ');
        foreach (var token in tokens)
            buttons.Add(Button.Parse(token.Span.Trim("[]\n")));

        return buttons;
    }

    private union Button(Append, Multiply, Divide, Replace, Oct, Bksp) // yay! discriminated union
    {
        public static Button Parse(ReadOnlySpan<char> text) => text switch
        {
            "oct" => new Oct(),
            "bksp" => new Bksp(),
            ['*', .. var n] => new Multiply(int.Parse(n, CultureInfo.InvariantCulture)),
            ['/', .. var n] => new Divide(int.Parse(n, CultureInfo.InvariantCulture)),
            [var from, '-', '>', var to] => new Replace(from, to),
            _ when int.TryParse(text, CultureInfo.InvariantCulture, out var n) => new Append(n),
            _ => throw new FormatException($"Unknown button: {text}"),
        };

        public int Press(int value) => this switch
        {
            Append(var n) => value * 10 + n,
            Multiply(var n) => value * n,
            Divide(var n) => value / n,
            Replace(var from, var to) => int.Parse(
                value.ToString(CultureInfo.InvariantCulture).Replace(from, to),
                CultureInfo.InvariantCulture),
            Oct => int.Parse(Convert.ToString(value, 8), CultureInfo.InvariantCulture),
            Bksp => value / 10,
        };
    }

    private readonly record struct Append(int N);
    private readonly record struct Multiply(int N);
    private readonly record struct Divide(int N);
    private readonly record struct Replace(char From, char To);
    private readonly record struct Oct;
    private readonly record struct Bksp;
}
