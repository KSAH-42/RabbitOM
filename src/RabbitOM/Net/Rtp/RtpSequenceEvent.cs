using System;
using System.Collections.Generic;

namespace RabbitOM.Net.Rtp
{
    public class RtpSequenceEvent : EventArgs
    {
        public RtpSequenceEvent( IReadOnlyCollection<RtpPacket> packets ) 
        {
            Packets = packets ?? throw new ArgumentNullException( nameof( packets ) );
        }

        public IReadOnlyCollection<RtpPacket> Packets { get; }
    }
}
