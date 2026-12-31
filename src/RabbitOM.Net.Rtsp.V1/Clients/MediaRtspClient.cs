using System;
using System.Collections.Generic;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public abstract class MediaRtspClient : IDisposable
    {
        public event EventHandler<RtspClientCommunicationStartedEventArgs> CommunicationStarted;

        public event EventHandler<RtspClientCommunicationStoppedEventArgs> CommunicationStopped;

        public event EventHandler<RtspClientConnectedEventArgs> Connected;

        public event EventHandler<RtspClientDisconnectedEventArgs> Disconnected;

        public event EventHandler<RtspPacketReceivedEventArgs> PacketReceived;

        public event EventHandler<RtspClientErrorEventArgs> Error;






        public abstract bool IsConnected { get; }

        public abstract bool IsCommunicationStarted { get; }

        public abstract bool IsCommunicationStopping { get; }

        public abstract MediaRtspClientConfiguration Configuration { get; }

        public abstract IReadOnlyDictionary<Guid,RtspTrackInfo> MediaTracks { get; }

        public abstract Guid? SelectedTrack { get; }





        public static void RaiseEvent( MediaRtspClient client , EventArgs e )
        {
            ArgumentNullException.ThrowIfNull( client );
            ArgumentNullException.ThrowIfNull( e );

            switch ( e )
            {
                case RtspPacketReceivedEventArgs eventArgs:
                    client.OnPacketReceived(eventArgs);
                    break;

                case RtspClientCommunicationStartedEventArgs eventArgs:
                    client.OnCommunicationStarted(eventArgs);
                    break;

                case RtspClientCommunicationStoppedEventArgs eventArgs:
                    client.OnCommunicationStopped(eventArgs);
                    break;

                case RtspClientConnectedEventArgs eventArgs:
                    client.OnConnected(eventArgs);
                    break;

                case RtspClientDisconnectedEventArgs eventArgs:
                    client.OnDisconnected(eventArgs);
                    break;

                case RtspClientErrorEventArgs eventArgs:
                    client.OnError(eventArgs);
                    break;
            }
        }






        public abstract bool Configure( MediaRtspClientConfiguration configuration );

        public abstract bool StartCommunication();

        public abstract void StopCommunication();

        public abstract void StopCommunication( TimeSpan shutdownTimeout );

        public abstract void Shutdown();

        public abstract bool WaitForConnection( TimeSpan timeout );

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected virtual void Dispose( bool disposing )
        {
        }

        protected virtual MediaRtspStateMachine CreateStateMachine()
        {
            // if we remove handler, etc.. and inject the session object
            // this class need the config, and increase coupling if we inject, config class, the session class, etc...
            // create a sealed class InnerSession {} or RtspNetworkSession {}
            // create an interface IMediaSession { }
            // create TcpMediaSession
            // create UdpMediaSession
            // create MulticastMediaSession
            // inject IMediaSession into the MediaRtspStateMachine and run
            return new MediaRtspStateMachine()
            {
                RetryTimeout = Configuration.RetryInterval,
                KeepAliveTimeout = Configuration.KeepAliveInterval,

                IsSetupMethod  = () => throw new NotImplementedException() ,
                IsCommunicationOpenedMethod = () => throw new NotImplementedException(),

                OpenCommunicationMethod = () => throw new NotImplementedException(),
                CloseCommunicationMethod = () => throw new NotImplementedException(),

                OptionsMethod = () => throw new NotImplementedException(),
                DescribeMethod = () => throw new NotImplementedException(),
                SetupMethod = () => throw new NotImplementedException(),
                PlayMethod = () => throw new NotImplementedException(),
                TearDownMethod = () => throw new NotImplementedException(),
                KeepAliveMethod = () => throw new NotImplementedException(),
            };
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
