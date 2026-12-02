using System;
using System.Buffers;
using System.Buffers.Binary;
using System.IO;
using Bedrock.Framework.Protocols;

namespace Protocols
{
    public class LengthPrefixedProtocol : IMessageReader<Message>, IMessageWriter<Message>
    {
        private readonly int _maximumMessageLength;

        public LengthPrefixedProtocol(int maximumMessageLength = 1024 * 1024)
        {
            if (maximumMessageLength < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maximumMessageLength));
            }

            _maximumMessageLength = maximumMessageLength;
        }

        public bool TryParseMessage(in ReadOnlySequence<byte> input, ref SequencePosition consumed, ref SequencePosition examined, out Message message)
        {
            var reader = new SequenceReader<byte>(input);
            if (!reader.TryReadBigEndian(out int length))
            {
                message = default;
                return false;
            }

            if (length < 0 || length > _maximumMessageLength)
            {
                throw new InvalidDataException($"The length-prefixed message size {length} is invalid. The maximum is {_maximumMessageLength} bytes.");
            }

            if (reader.Remaining < length)
            {
                message = default;
                return false;
            }

            var payload = input.Slice(reader.Position, length);
            message = new Message(payload);

            consumed = payload.End;
            examined = consumed;
            return true;
        }

        public void WriteMessage(Message message, IBufferWriter<byte> output)
        {
            if (message.Payload.Length > _maximumMessageLength)
            {
                throw new InvalidDataException($"The message size {message.Payload.Length} exceeds the maximum of {_maximumMessageLength} bytes.");
            }

            var lengthBuffer = output.GetSpan(4);
            BinaryPrimitives.WriteInt32BigEndian(lengthBuffer, (int)message.Payload.Length);
            output.Advance(4);
            foreach (var memory in message.Payload)
            {
                output.Write(memory.Span);
            }
        }
    }

    public struct Message
    {
        public Message(byte[] payload) : this(new ReadOnlySequence<byte>(payload))
        {

        }

        public Message(ReadOnlySequence<byte> payload)
        {
            Payload = payload;
        }

        public ReadOnlySequence<byte> Payload { get; }
    }
}
