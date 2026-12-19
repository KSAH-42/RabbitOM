using System;

namespace RabbitOM.Net.Rtp.Pcm
{
    public class L16SampleBuilder : RtpSampleBuilder
    {
        protected override void OnPacketAdding( RtpPacketAddingValueEventArgs e )
        {
            base.OnPacketAdding( e );

            e.CanContinue &= e.Packet.Type == RtpPacketType.L16_A || e.Packet.Type == RtpPacketType.L16_B;
        }
    }
}
