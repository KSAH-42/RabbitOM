using System;

namespace RabbitOM.Net.Rtp.Pcm
{
    public class L8SampleBuilder : RtpSampleBuilder
    {
        protected override void OnPacketAdding( RtpPacketAddingValueEventArgs e )
        {
            base.OnPacketAdding( e );

            e.CanContinue &= e.Packet.Type == RtpPacketType.CN;
        }
    }
}
