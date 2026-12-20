using System;

namespace RabbitOM.Net.Rtsp
{
    public sealed class RtspChunkQueue : RtspConcurrentQueue<byte[]>
    {
        public RtspChunkQueue()
        {
        }

        public RtspChunkQueue( int maximum ) : base( maximum )
        {
        }

        protected override bool OnValidate( byte[] chunk )
        {
            return chunk != null && chunk.Length > 0;
        }
    }
}
