using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    using RabbitOM.Threading;

	public abstract class MediaRtspClient : IDisposable
    {
        public event EventHandler<RtspClientCommunicationStartedEventArgs> CommunicationStarted;

        public event EventHandler<RtspClientCommunicationStoppedEventArgs> CommunicationStopped;

        public event EventHandler<RtspClientConnectedEventArgs> Connected;

        public event EventHandler<RtspClientDisconnectedEventArgs> Disconnected;

        public event EventHandler<RtspPacketReceivedEventArgs> PacketReceived;

        public event EventHandler<RtspClientErrorEventArgs> Error;




        protected readonly MediaRtspNetworkSession _networkSession = new MediaRtspNetworkSession( new RtspConnection() );
        private readonly BackgroundWorker _thread = new BackgroundWorker("Rtsp - client thread");
        private MediaRtspClientConfiguration _configuration;




        public bool IsCommunicationStarted
        {
            get => _thread.IsStarted;
        }

        public bool IsCommunicationStopping
        {
            get => _thread.IsStopping;
        }

        public bool IsConnected
        {
            get => _networkSession.IsConnected;
        }

        public IReadOnlyDictionary<Guid,RtspTrackInfo> MediaTracks
        {
            get => _networkSession.MediaTracks;
        }

        public Guid? SelectedTrack
        {
            get => _networkSession.SelectedTrack?.UniqueId;
        }

        public MediaRtspClientConfiguration Configuration
        {
            get => _configuration ?? MediaRtspClientConfiguration.Empty;
        }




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

                default:
                    Debug.Assert( false , $"The event {e.GetType()} is not supported" );
                    break;
            }
        }




        public bool Configure( MediaRtspClientConfiguration configuration )
        {
            ArgumentNullException.ThrowIfNull( configuration );

            if ( _thread.IsStarted )
            {
                return false;
            }

            _configuration = configuration;

            return true;
        }

        public bool StartCommunication()
        {
            return _thread.Start( () =>
            {
                using ( var runner = new MediaRtspStateMachineRunner( CreateStateMachine() ) { KeepAliveInterval = Configuration.KeepAliveInterval , RetryInterval = Configuration.RetryInterval } )
                {
                    while ( _thread.CanContinue( runner.IdleTimeout ) )
                    {
                        runner.Run();
                    }
                }
            } );
        }

        public void StopCommunication()
        {
            _thread.Stop();
        }

        public void StopCommunication( TimeSpan shutdownTimeout )
        {
            if ( ! _thread.Stop( shutdownTimeout ) )
            {
                _networkSession.Abort();
            }

            _thread.Stop();
        }

        public void Shutdown()
        {
            _thread.Shutdown();
        }

        public bool WaitForConnection( TimeSpan timeout )
        {
            return _networkSession.WaitForConnection( timeout );
        }

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected virtual void Dispose( bool disposing )
        {
            if ( disposing )
            {
                _thread.Stop();
                _networkSession.Dispose();
            }
        }

        protected virtual IStateMachine CreateStateMachine()
        {
            return new MediaRtspStateMachine( _networkSession , Configuration );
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
