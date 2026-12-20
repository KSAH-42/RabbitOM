using System;

namespace RabbitOM.Net.Rtsp
{
    public sealed class RtspEventConcurrentQueue : RtspConcurrentQueue<EventArgs>
    {
        public RtspEventConcurrentQueue()
        {
        }

        public RtspEventConcurrentQueue( int maximum ) : base( maximum )
        {
        }

        protected override bool OnValidate( EventArgs eventArgs )
        {
            return eventArgs != null;
        }
    }
}
