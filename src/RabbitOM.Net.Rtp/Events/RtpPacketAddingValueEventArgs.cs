using System;

namespace RabbitOM.Net.Rtp
{
    public struct RtpPacketAddingValueEventArgs
    {
        public RtpPacketAddingValueEventArgs( RtpPacket packet  )
            : this ( packet , true )
        {
        }

        public RtpPacketAddingValueEventArgs( RtpPacket packet , bool canContinue )
        {
            Packet = packet ?? throw new ArgumentNullException( nameof( packet ) );
            CanContinue = canContinue;
        }

        public RtpPacket Packet { get; }

        public bool CanContinue { get; set; }
    }
}
