using System;

namespace RabbitOM.Net.Rtp
{
    public interface IMediaBuilder
    {
        event EventHandler<RtpPacketAddingValueEventArgs> PacketAdding;

        event EventHandler<RtpPacketAddedValueEventArgs> PacketAdded;

        event EventHandler<RtpPacketsLostValueEventArgs> PacketsLost;

        event EventHandler<RtpMediaBuildedValueEventArgs> MediaBuilded;

        event EventHandler Cleared;




        void AddPacket( RtpPacket packet );

        void Clear();
    }
}
