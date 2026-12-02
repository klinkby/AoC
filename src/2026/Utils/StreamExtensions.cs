using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Klinkby.AoC2026.Utils;

[DebuggerStepThrough]
internal static class StreamExtensions
{
    extension(Stream stream)
    {
        /// <summary>
        ///     Reads the UTF-8 stream forward-only through the caller's <paramref name="buffer" /> (e.g. <c>stackalloc</c>) and
        ///     parses the tokens between <paramref name="delimiter" />, or every single byte as a token if it is <c>null</c>.
        ///     Allocation-free; a token and its delimiter must fit in the buffer. Numbers ignore surrounding white space (e.g. <c>\r</c>).
        /// </summary>
        [SuppressMessage("Reliability", "CA2000", Justification = "Ownership transfers to ValueEnumerable; Dispose is a no-op")]
        public ValueEnumerable<ParseEnumerator<T>, T> Enumerate<T>(Span<byte> buffer, char? delimiter = '\n')
            where T : IUtf8SpanParsable<T>
        {
            if (delimiter is { } value && !char.IsAscii(value))
                throw new ArgumentException("Delimiter must be ASCII.", nameof(delimiter));
            return new(new(stream, buffer, (byte?)delimiter));
        }
    }

    internal ref struct ParseEnumerator<T>(Stream stream, Span<byte> buffer, byte? delimiter) : IValueEnumerator<T>
        where T : IUtf8SpanParsable<T>
    {
        private readonly Span<byte> _buffer = buffer;
        private int _start;
        private int _end;
        private bool _endOfStream;

        public bool TryGetNext(out T current)
        {
            while (true)
            {
                ReadOnlySpan<byte> unread = _buffer[_start.._end];
                // Token length and the bytes it consumes (incl. delimiter); -1 when no complete token is buffered
                (int length, int consumed) = delimiter switch
                {
                    _ when unread.IsEmpty => (-1, 0),
                    null => (1, 1),
                    { } value when unread.IndexOf(value) is var index and >= 0 => (index, index + 1),
                    _ when _endOfStream => (unread.Length, unread.Length),
                    _ => (-1, 0)
                };

                if (length >= 0)
                {
                    current = T.Parse(unread[..length], CultureInfo.InvariantCulture);
                    _start += consumed;
                    return true;
                }

                if (_endOfStream)
                {
                    current = default!;
                    return false;
                }

                // No complete token: move the partial one to the front and read more
                unread.CopyTo(_buffer);
                (_start, _end) = (0, unread.Length);
                if (_end == _buffer.Length)
                    throw new InvalidOperationException("Token does not fit in the buffer.");

                int read = stream.Read(_buffer[_end..]);
                _endOfStream = read == 0;
                _end += read;
            }
        }

        public readonly bool TryGetNonEnumeratedCount(out int count)
        {
            count = 0;
            return false;
        }

        public readonly bool TryGetSpan(out ReadOnlySpan<T> span)
        {
            span = default;
            return false;
        }

        public readonly bool TryCopyTo(scoped Span<T> destination, Index offset) => false;

        public readonly void Dispose()
        {
        }
    }
}
