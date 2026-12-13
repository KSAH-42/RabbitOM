using System;

namespace RabbitOM.Net.RtspV2.Transports
{
    public sealed class RtspMessageReaderService
    {
        private readonly IMessageReader _reader;

        public RtspMessageReaderService( IMessageReader reader )
        {
            _reader = reader ?? throw new ArgumentNullException( nameof( reader ) );
        }

        public RtspMessage ReadMessage()
        {
            var prefix = _reader.PeekValue();

            if ( ! prefix.HasValue )
            {
                return null;
            }

            if ( prefix.Value == '$' )
            {
                return _reader.ReadInterleavedMessage();
            }

            // if ( prefix.Value == 0x1D ) return _reader.ReadInterleavedMessageV2();
            // if ( prefix.Value == 0x1E ) return _reader.ReadInterleavedMessageV3();
            // if ( prefix.Value == 0x1F ) return _reader.ReadInterleavedMessageV4();

            return _reader.ReadControlMessage();
        }
    }
}
