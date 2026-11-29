using System;

namespace RabbitOM.Net.Rtp
{
    public struct RtpPacketAddingEventArgs
    {
        public RtpPacketAddingEventArgs( RtpPacket packet  )
            : this ( packet , true )
        {
        }

        public RtpPacketAddingEventArgs( RtpPacket packet , bool canContinue )
        {
            Packet = packet ?? throw new ArgumentNullException( nameof( packet ) );
            CanContinue = canContinue;
        }

        public RtpPacket Packet { get; }

        public bool CanContinue { get; set; }
    }
}
