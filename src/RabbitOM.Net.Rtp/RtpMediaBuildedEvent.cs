using System;

namespace RabbitOM.Net.Rtp
{
    public struct RtpMediaBuildedEvent
    {
        public RtpMediaBuildedEvent( RtpMediaElement element )
        {
            MediaElement = element ?? throw new ArgumentNullException( nameof( element ) );
        }

        public DateTime TimeStamp { get; } = DateTime.Now;

        public RtpMediaElement MediaElement { get; }
    }
}
