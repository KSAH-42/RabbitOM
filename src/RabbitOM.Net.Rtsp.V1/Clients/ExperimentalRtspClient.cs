// RabbitOM.Net.Rtsp.V1
// RabbitOM.Net.Rtsp.V2
using System;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public abstract class ExperimentalRtspClient : IRtspClient
    {
        public event EventHandler<RtspClientCommunicationStartedEventArgs> CommunicationStarted;
        public event EventHandler<RtspClientCommunicationStoppedEventArgs> CommunicationStopped;
        public event EventHandler<RtspClientConnectedEventArgs> Connected;
        public event EventHandler<RtspClientDisconnectedEventArgs> Disconnected;
        public event EventHandler<RtspPacketReceivedEventArgs> PacketReceived;
        public event EventHandler<RtspClientErrorEventArgs> Error;




        public abstract object SyncRoot { get; }

        public abstract IRtspClientConfiguration Configuration { get; }

        public abstract bool IsConnected { get; }

        public abstract bool IsCommunicationStarted { get; }

        public abstract bool IsCommunicationStopping { get; }




        public abstract bool StartCommunication();

        public abstract void StopCommunication();

        public abstract void StopCommunication( TimeSpan shutdownTimeout );

        public abstract bool WaitForConnected( TimeSpan timeout );

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected virtual void Dispose( bool disposing )
        {
        }



        protected virtual void OnCommunicationStarted( RtspClientCommunicationStartedEventArgs e )
        {
            CommunicationStarted?.TryInvoke( this, e );
        }

        protected virtual void OnCommunicationStopped( RtspClientCommunicationStoppedEventArgs e )
        {
            CommunicationStopped?.TryInvoke( this, e );
        }

        protected virtual void OnConnected( RtspClientConnectedEventArgs e )
        {
            Connected?.TryInvoke( this, e );
        }

        protected virtual void OnDisconnected( RtspClientDisconnectedEventArgs e )
        {
            Disconnected?.TryInvoke( this, e );
        }

        protected virtual void OnPacketReceived( RtspPacketReceivedEventArgs e )
        {
            PacketReceived?.TryInvoke( this, e );
        }

        protected virtual void OnError( RtspClientErrorEventArgs e )
        {
            Error?.TryInvoke( this, e );
        }
    }
}
