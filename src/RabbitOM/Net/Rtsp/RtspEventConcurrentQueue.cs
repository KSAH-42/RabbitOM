using System;

namespace RabbitOM.Net.Rtsp
{
    /// <summary>
    /// Represent a event circular queue
    /// </summary>
    public sealed class RtspEventConcurrentQueue : RtspConcurrentQueue<EventArgs>
    {
        /// <summary>
        /// Initialize a new instance
        /// </summary>
        public RtspEventConcurrentQueue()
        {
        }

        /// <summary>
        /// Initialize a new instance
        /// </summary>
        /// <param name="maximum ">the maximum of packets allowed</param>
        /// <exception cref="ArgumentOutOfRangeException"/>
        public RtspEventConcurrentQueue( int maximum ) : base( maximum )
        {
        }

        /// <summary>
        /// Occurs during a custom validation
        /// </summary>
        /// <param name="eventArgs">the action</param>
        /// <returns>returns true for a success, otherwise false</returns>
        protected override bool OnValidate( EventArgs eventArgs )
        {
            return eventArgs != null;
        }
    }
}
