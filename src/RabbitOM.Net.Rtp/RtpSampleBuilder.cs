using System;

namespace RabbitOM.Net.Rtp
{
    public abstract class RtpSampleBuilder : IMediaBuilder , IDisposable
    {
        public event EventHandler<RtpPacketAddingValueEventArgs> PacketAdding;

        public event EventHandler<RtpPacketAddedValueEventArgs> PacketAdded;

        public event EventHandler<RtpPacketsLostValueEventArgs> PacketsLost;

        public event EventHandler<RtpMediaBuildedValueEventArgs> MediaBuilded;

        public event EventHandler Cleared;









        public void AddPacket( RtpPacket packet )
        {
            if ( packet == null )
            {
                throw new ArgumentNullException( nameof( packet ) );
            }

            var addingPacket = new RtpPacketAddingValueEventArgs( packet );

            OnPacketAdding( addingPacket );

            if ( ! addingPacket.CanContinue )
            {
                return;
            }

            OnPacketAdded( new RtpPacketAddedValueEventArgs( packet ) );

            var mediaSample = CreateMediaSample( packet );

            if ( mediaSample == null || mediaSample.Buffer == null || mediaSample.Buffer.Length == 0 )
            {
                return;
            }

            OnMediaBuilded( new RtpMediaBuildedValueEventArgs( mediaSample ) );
        }

        public void Clear()
        {
            OnCleared( EventArgs.Empty );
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







        protected virtual void OnPacketAdding( RtpPacketAddingValueEventArgs e )
        {
            PacketAdding?.TryInvoke( this , e );
        }

        protected virtual void OnPacketAdded( RtpPacketAddedValueEventArgs e )
        {
            PacketAdded?.TryInvoke( this , e );
        }

        protected virtual void OnPacketsLost( RtpPacketsLostValueEventArgs e )
        {
            PacketsLost?.TryInvoke( this , e );
        }

        protected virtual void OnMediaBuilded( RtpMediaBuildedValueEventArgs e )
        {
            MediaBuilded?.TryInvoke( this , e );
        }

        protected virtual void OnCleared( EventArgs e )
        {
            Cleared?.TryInvoke( this , e );
        }
    }
}
