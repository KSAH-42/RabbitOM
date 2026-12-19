using System;

namespace RabbitOM.Net.Rtp.Pcm
{
    public class G711ALawSampleBuilder : RtpSampleBuilder
    {
        protected override void OnPacketAdding( RtpPacketAddingValueEventArgs e )
        {
            base.OnPacketAdding( e );

            e.CanContinue &= e.Packet.Type == RtpPacketType.PCM_A;
        }
    }
}
