using System;

namespace RabbitOM.Net.Rtp
{
    public abstract class RtpSampleBuilder : IMediaBuilder , IDisposable
    {
        public event EventHandler<RtpPacketAddingEvent> PacketAdding;

        public event EventHandler<RtpPacketAddedEvent> PacketAdded;

        public event EventHandler<RtpPacketsLostEvent> PacketsLost;

        public event EventHandler<RtpMediaBuildedEvent> MediaBuilded;

        public event EventHandler<RtpClearedEvent> Cleared;









        public void AddPacket( RtpPacket packet )
        {
            if ( packet == null )
            {
                throw new ArgumentNullException( nameof( packet ) );
            }

            var addingPacket = new RtpPacketAddingEvent( packet );

            OnPacketAdding( addingPacket );

            if ( ! addingPacket.CanContinue )
            {
                return;
            }

            OnPacketAdded( new RtpPacketAddedEvent( packet ) );

            var mediaSample = CreateMediaSample( packet );

            if ( mediaSample == null || mediaSample.Buffer == null || mediaSample.Buffer.Length == 0 )
            {
                return;
            }

            OnMediaBuilded( new RtpMediaBuildedEvent( mediaSample ) );
        }

        public void Clear()
        {
            OnCleared( RtpClearedEvent.Default );
        }

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected virtual void Dispose( bool disposing )
        {
        }







        protected virtual RtpMediaElement CreateMediaSample( RtpPacket packet )
        {
            return new RtpMediaElement( packet.Payload.ToArray() );
        }







        protected virtual void OnPacketAdding( RtpPacketAddingEvent e )
        {
            PacketAdding?.TryInvoke( this , e );
        }

        protected virtual void OnPacketAdded( RtpPacketAddedEvent e )
        {
            PacketAdded?.TryInvoke( this , e );
        }

        protected virtual void OnPacketsLost( RtpPacketsLostEvent e )
        {
            PacketsLost?.TryInvoke( this , e );
        }

        protected virtual void OnMediaBuilded( RtpMediaBuildedEvent e )
        {
            MediaBuilded?.TryInvoke( this , e );
        }

        protected virtual void OnCleared( RtpClearedEvent e )
        {
            Cleared?.TryInvoke( this , e );
        }
    }
}
