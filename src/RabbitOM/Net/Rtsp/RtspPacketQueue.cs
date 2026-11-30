using System;

namespace RabbitOM.Net.Rtsp
{
    /// <summary>
    /// Represent a packet circular queue
    /// </summary>
    public sealed class RtspPacketQueue : RtspConcurrentQueue<RtspPacket>
    {
        /// <summary>
        /// Initialize a new instance
        /// </summary>
        public RtspPacketQueue()
        {
        }

        /// <summary>
        /// Initialize a new instance
        /// </summary>
        /// <param name="maximum ">the maximum of packets allowed</param>
        /// <exception cref="ArgumentOutOfRangeException"/>
        public RtspPacketQueue( int maximum ) : base( maximum )
        {
        }

        /// <summary>
        /// Occurs during a custom validation
        /// </summary>
        /// <param name="packet">the packet</param>
        /// <returns>returns true for a success, otherwise false</returns>
        protected override bool OnValidate( RtspPacket packet )
        {
            return packet != null;
        }
    }
}
