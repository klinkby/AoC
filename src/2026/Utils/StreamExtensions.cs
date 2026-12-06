using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;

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
            ValidateDelimiter(delimiter);
            return new(new(new(stream, buffer, (byte?)delimiter)));
        }

        /// <summary>
        ///     Reads the UTF-8 stream forward-only through the caller's <paramref name="buffer" /> and yields the tokens between
        ///     <paramref name="delimiter" /> decoded into <paramref name="chars" />. Each item is only valid until the next
        ///     iteration. Allocation-free per item; a token must fit in both buffers.
        /// </summary>
        [SuppressMessage("Reliability", "CA2000", Justification = "Ownership transfers to ValueEnumerable; Dispose is a no-op")]
        public ValueEnumerable<CharEnumerator, ReadOnlyMemory<char>> Enumerate(Span<byte> buffer, char delimiter = '\n', Memory<char> chars = default)
        {
            if (chars.IsEmpty) chars = new char[buffer.Length];
            ValidateDelimiter(delimiter);
            return new(new(new(stream, buffer, (byte)delimiter), chars));
        }
    }

    private static void ValidateDelimiter(char? delimiter)
    {
        if (delimiter is { } value && !char.IsAscii(value))
            throw new ArgumentException("Delimiter must be ASCII.", nameof(delimiter));
    }

    /// <summary>Splits a UTF-8 stream into byte tokens, refilling the caller's buffer as needed.</summary>
    internal ref struct TokenReader(Stream stream, Span<byte> buffer, byte? delimiter)
    {
        private readonly Span<byte> _buffer = buffer;
        private int _start;
        private int _end;
        private bool _endOfStream;

        public bool TryRead(out ReadOnlySpan<byte> token)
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
                    token = unread[..length];
                    _start += consumed;
                    return true;
                }

                if (_endOfStream)
                {
                    token = default;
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
    }

    internal ref struct ParseEnumerator<T>(TokenReader reader) : IValueEnumerator<T>
        where T : IUtf8SpanParsable<T>
    {
        private TokenReader _reader = reader;

        public bool TryGetNext(out T current)
        {
            if (_reader.TryRead(out var token))
            {
                current = T.Parse(token, CultureInfo.InvariantCulture);
                return true;
            }

            current = default!;
            return false;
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

    /// <summary>Enumerator of UTF-8 tokens decoded into a reused char buffer.</summary>
    internal ref struct CharEnumerator(TokenReader reader, Memory<char> chars) : IValueEnumerator<ReadOnlyMemory<char>>
    {
        private TokenReader _reader = reader;

        public bool TryGetNext(out ReadOnlyMemory<char> current)
        {
            if (_reader.TryRead(out var token))
            {
                current = chars[..Encoding.UTF8.GetChars(token, chars.Span)];
                return true;
            }

            current = default;
            return false;
        }

        public readonly bool TryGetNonEnumeratedCount(out int count)
        {
            count = 0;
            return false;
        }

        public readonly bool TryGetSpan(out ReadOnlySpan<ReadOnlyMemory<char>> span)
        {
            span = default;
            return false;
        }

        public readonly bool TryCopyTo(scoped Span<ReadOnlyMemory<char>> destination, Index offset) => false;

        public readonly void Dispose()
        {
        }
    }
}
