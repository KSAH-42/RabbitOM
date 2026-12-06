using System;

namespace RabbitOM.Net.Rtp
{
    public sealed class RtpMediaBuilderProxy : IMediaBuilder , IDisposable
    {
        public event EventHandler<RtpPacketAddingEvent> PacketAdding;

        public event EventHandler<RtpPacketAddedEvent> PacketAdded;

        public event EventHandler<RtpPacketsLostEvent> PacketsLost;

        public event EventHandler<RtpMediaBuildedEvent> MediaBuilded;

        public event EventHandler<RtpClearedEvent> Cleared;







        private readonly object _lock = new object();

        private volatile IMediaBuilder _builder;






        public void AddPacket( RtpPacket packet )
        {
            var builder = _builder;

            builder?.AddPacket( packet );
        }

        public void Clear()
        {
            var builder = _builder;

            builder?.Clear();
        }

        public void Setup( Func<IMediaBuilder> factory )
        {
            if ( factory == null )
            {
                throw new ArgumentNullException( nameof( factory ) );
            }

            lock ( _lock )
            {
                if ( _builder != null )
                {
                    throw new InvalidOperationException( "the builder must be disposed first" );
                }

                _builder = factory();

                _builder.PacketAdded += Builder_PacketAdded;
                _builder.PacketAdding += Builder_PacketAdding;
                _builder.PacketsLost += Builder_PacketsLost;
                _builder.MediaBuilded += Builder_MediaBuilded;
                _builder.Cleared += Builder_Cleared;
            }
        }

        public void Dispose()
        {
            lock ( _lock )
            {
                if ( _builder == null )
                {
                    return;
                }

                _builder.PacketAdded -= Builder_PacketAdded;
                _builder.PacketAdding -= Builder_PacketAdding;
                _builder.PacketsLost -= Builder_PacketsLost;
                _builder.MediaBuilded -= Builder_MediaBuilded;
                _builder.Cleared -= Builder_Cleared;

                if ( _builder is IDisposable disposable )
                {
                    disposable.Dispose();
                }

                _builder = null;
            }
        }








        private void Builder_PacketAdding( object sender , RtpPacketAddingEvent e )
        {
            PacketAdding?.TryInvoke( this , e );
        }

        private void Builder_PacketAdded( object sender , RtpPacketAddedEvent e )
        {
            PacketAdded?.TryInvoke( this , e );
        }

        private void Builder_PacketsLost( object sender , RtpPacketsLostEvent e )
        {
            PacketsLost?.TryInvoke( this , e );
        }

        private void Builder_MediaBuilded( object sender , RtpMediaBuildedEvent e )
        {
            MediaBuilded?.TryInvoke( this , e );
        }

        private void Builder_Cleared( object sender , RtpClearedEvent e )
        {
            Cleared?.TryInvoke( this , e );
        }
    }
}
