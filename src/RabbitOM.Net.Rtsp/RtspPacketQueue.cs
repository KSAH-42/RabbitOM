using System;

namespace RabbitOM.Net.Rtsp
{
    public sealed class RtspPacketQueue : RtspConcurrentQueue<RtspPacket>
    {
        public RtspPacketQueue()
        {
        }

        public RtspPacketQueue( int maximum ) : base( maximum )
        {
        }

        protected override bool OnValidate( RtspPacket packet )
        {
            return packet != null;
        }
    }
}
