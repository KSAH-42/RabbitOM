using System;

namespace RabbitOM.Net.Rtp
{
    public struct RtpPacketsLostEventArgs
    {
        public RtpPacketsLostEventArgs( int numberOfPacketLost  )
        {
            if ( numberOfPacketLost < 0 )
            {
                throw new ArgumentException( "invalid count number" , nameof( numberOfPacketLost ) );
            }

            NumberOfPacketLost = numberOfPacketLost;
        }

        public int NumberOfPacketLost
        {
            get;
        }
    }
}
