using System;
using System.Buffers;
using System.Net.Http;
using System.Text;

namespace Bedrock.Framework.Protocols
{
    public class Http1RequestMessageReader : IMessageReader<HttpRequestMessage>
    {
        private ReadOnlySpan<byte> NewLine => new byte[] { (byte)'\r', (byte)'\n' };
        private ReadOnlySpan<byte> TrimChars => new byte[] { (byte)' ', (byte)'\t' };

        private HttpRequestMessage _httpRequestMessage = new HttpRequestMessage();

        private State _state;

        public Http1RequestMessageReader(HttpContent content)
        {
            _httpRequestMessage.Content = content;
        }

        public bool TryParseMessage(in ReadOnlySequence<byte> input, ref SequencePosition consumed, ref SequencePosition examined, out HttpRequestMessage message)
        {
            var sequenceReader = new SequenceReader<byte>(input);
            message = null;

            switch (_state)
            {
                case State.StartLine:
                    if (!sequenceReader.TryReadTo(out ReadOnlySequence<byte> method, (byte)' '))
                    {
                        return false;
                    }

                    if (!sequenceReader.TryReadTo(out ReadOnlySequence<byte> path, (byte)' '))
                    {
                        return false;
                    }

                    if (!sequenceReader.TryReadTo(out ReadOnlySequence<byte> _, NewLine))
                    {
                        return false;
                    }

                    _httpRequestMessage.Method = new HttpMethod(DecodeAscii(method));
                    // HTTP/1 request-target can be relative (origin-form) or absolute
                    // (absolute-form), for example when using a proxy.
                    _httpRequestMessage.RequestUri = new Uri(DecodeAscii(path), UriKind.RelativeOrAbsolute);
                    _httpRequestMessage.Version = new Version(1, 1);

                    _state = State.Headers;

                    consumed = sequenceReader.Position;

                    goto case State.Headers;

                case State.Headers:
                    while (sequenceReader.TryReadTo(out ReadOnlySequence<byte> headerLine, NewLine))
                    {
                        if (headerLine.Length == 0)
                        {
                            consumed = sequenceReader.Position;
                            examined = consumed;

                            message = _httpRequestMessage;

                            // End of headers
                            _state = State.Body;
                            break;
                        }

                        // Parse the header
                        ParseHeader(headerLine, out var headerName, out var headerValue);

                        var key = Encoding.ASCII.GetString(headerName.Trim(TrimChars));
                        var value = Encoding.ASCII.GetString(headerValue.Trim(TrimChars));

                        if (!_httpRequestMessage.Headers.TryAddWithoutValidation(key, value))
                        {
                            _httpRequestMessage.Content.Headers.TryAddWithoutValidation(key, value);
                        }

                        consumed = sequenceReader.Position;
                    }
                    break;
            }

            return _state == State.Body;
        }

        internal static void ParseHeader(in ReadOnlySequence<byte> headerLine, out ReadOnlySpan<byte> headerName, out ReadOnlySpan<byte> headerValue)
        {
            if (headerLine.IsSingleSegment)
            {
                var span = headerLine.FirstSpan;
                var colon = span.IndexOf((byte)':');
                headerName = span.Slice(0, colon);
                headerValue = span.Slice(colon + 1);
            }
            else
            {
                var headerReader = new SequenceReader<byte>(headerLine);
                headerReader.TryReadTo(out ReadOnlySequence<byte> nameSequence, (byte)':');
                var valueSequence = headerReader.Sequence.Slice(headerReader.Position);
                headerName = nameSequence.ToArray();
                headerValue = valueSequence.ToArray();
            }
        }

        internal static string DecodeAscii(in ReadOnlySequence<byte> value)
        {
            return value.IsSingleSegment
                ? Encoding.ASCII.GetString(value.FirstSpan)
                : Encoding.ASCII.GetString(value.ToArray());
        }

        private enum State
        {
            StartLine,
            Headers,
            Body
        }
    }
}
