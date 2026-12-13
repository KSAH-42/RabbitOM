using System;

namespace RabbitOM.Net.Rtp
{
    public struct RtpPacketAddedEvent
    {
        public RtpPacketAddedEvent( RtpPacket packet  )
        {
            Packet = packet ?? throw new ArgumentNullException( nameof( packet ) );
        }

        public RtpPacket Packet { get; }
    }
}
