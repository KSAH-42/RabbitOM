using System;

namespace RabbitOM.Net.Rtp
{
    public struct RtpPacketAddingEvent
    {
        public RtpPacketAddingEvent( RtpPacket packet  )
            : this ( packet , true )
        {
        }

        public RtpPacketAddingEvent( RtpPacket packet , bool canContinue )
        {
            Packet = packet ?? throw new ArgumentNullException( nameof( packet ) );
            CanContinue = canContinue;
        }

        public RtpPacket Packet { get; }

        public bool CanContinue { get; set; }
    }
}
