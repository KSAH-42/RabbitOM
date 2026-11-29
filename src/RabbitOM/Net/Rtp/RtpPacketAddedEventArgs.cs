using System;

namespace RabbitOM.Net.Rtp
{
    public struct RtpPacketAddedEventArgs
    {
        public RtpPacketAddedEventArgs( RtpPacket packet  )
        {
            Packet = packet ?? throw new ArgumentNullException( nameof( packet ) );
        }

        public RtpPacket Packet { get; }
    }
}
