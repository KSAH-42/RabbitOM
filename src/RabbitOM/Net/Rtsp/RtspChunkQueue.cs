using System;

namespace RabbitOM.Net.Rtsp
{
    /// <summary>
    /// Represent a chunk circular queue
    /// </summary>
    public sealed class RtspChunkQueue : RtspConcurrentQueue<byte[]>
    {
        /// <summary>
        /// Initialize a new instance
        /// </summary>
        public RtspChunkQueue()
        {
        }

        /// <summary>
        /// Initialize a new instance
        /// </summary>
        /// <param name="maximum ">the maximum of packets allowed</param>
        /// <exception cref="ArgumentOutOfRangeException"/>
        public RtspChunkQueue( int maximum ) : base( maximum )
        {
        }

        /// <summary>
        /// Occurs during a custom validation
        /// </summary>
        /// <param name="chunk">the chunk</param>
        /// <returns>returns true for a success, otherwise false</returns>
        protected override bool OnValidate( byte[] chunk )
        {
            return chunk != null && chunk.Length > 0;
        }
    }
}
