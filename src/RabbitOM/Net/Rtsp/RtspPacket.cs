using System;

namespace RabbitOM.Net.Rtsp
{
    public class RtspPacket
    {
        public readonly static RtspPacket Null = new RtspPacket( new byte[0] );

        public RtspPacket( byte[] data )
        {
            Data = data;
        }

        public RtspPacket( byte[] data , byte channel )
        {
            Data = data;
            Channel = channel;
        }

        public byte[] Data { get; }

        public byte? Channel { get; }
    }
}
