using System;

namespace RabbitOM.Net.Rtp
{
    public struct RtpPacketAddedValueEventArgs
    {
        public RtpPacketAddedValueEventArgs( RtpPacket packet  )
        {
            Packet = packet ?? throw new ArgumentNullException( nameof( packet ) );
        }

        public RtpPacket Packet { get; }
    }
}
