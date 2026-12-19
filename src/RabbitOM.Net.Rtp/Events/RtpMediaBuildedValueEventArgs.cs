using System;

namespace RabbitOM.Net.Rtp
{
    public struct RtpMediaBuildedValueEventArgs
    {
        public RtpMediaBuildedValueEventArgs( RtpMediaElement element )
        {
            MediaElement = element ?? throw new ArgumentNullException( nameof( element ) );
        }

        public DateTime TimeStamp { get; } = DateTime.Now;

        public RtpMediaElement MediaElement { get; }
    }
}
