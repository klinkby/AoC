using System.Buffers;
using System.Diagnostics;
using System.Text;

namespace Klinkby.AoC2026.Utils;

[DebuggerStepThrough]
internal static class StreamExtensions
{
    extension(Stream stream)
    {
        /// <summary>
        ///     Reads the (seekable, Latin-1) stream into a pooled buffer and enumerates the tokens between <paramref name="splitter" />.
        ///     Allocation-free once the pool is warm. Use with <c>foreach</c>, which returns the buffer.
        /// </summary>
        public SplitEnumerator ReadSplit(char splitter)
        {
            int length = checked((int)(stream.Length - stream.Position));
            byte[] bytes = ArrayPool<byte>.Shared.Rent(length);
            char[] chars = ArrayPool<char>.Shared.Rent(length);
            stream.ReadExactly(bytes, 0, length);
            Encoding.Latin1.GetChars(bytes.AsSpan(0, length), chars);
            ArrayPool<byte>.Shared.Return(bytes);
            // Inputs end with a newline: trim it so there is no trailing empty token
            return new(chars, chars.AsSpan(0, length).TrimEnd(splitter), splitter);
        }
    }

    internal ref struct SplitEnumerator(char[] buffer, ReadOnlySpan<char> text, char splitter) : IDisposable
    {
        private MemoryExtensions.SpanSplitEnumerator<char> _ranges = text.Split(splitter);

        public readonly ReadOnlySpan<char> Current
        {
            get => field[_ranges.Current].TrimEnd('\r');
        } = text;

        public readonly SplitEnumerator GetEnumerator() => this;
        public bool MoveNext() => _ranges.MoveNext();
        public readonly void Dispose() => ArrayPool<char>.Shared.Return(buffer);
    }
}
