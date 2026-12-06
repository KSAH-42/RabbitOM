using System;

namespace RabbitOM.Net.Rtp
{
    public interface IMediaBuilder
    {
        event EventHandler<RtpPacketAddingEvent> PacketAdding;

        event EventHandler<RtpPacketAddedEvent> PacketAdded;

        event EventHandler<RtpPacketsLostEvent> PacketsLost;

        event EventHandler<RtpMediaBuildedEvent> MediaBuilded;

        event EventHandler<RtpClearedEvent> Cleared;




        void AddPacket( RtpPacket packet );

        void Clear();
    }
}
