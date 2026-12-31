using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    using RabbitOM.Threading;

	public abstract class RtspMediaClient : IDisposable
    {
        public event EventHandler<RtspClientCommunicationStartedEventArgs> CommunicationStarted;

        public event EventHandler<RtspClientCommunicationStoppedEventArgs> CommunicationStopped;

        public event EventHandler<RtspClientConnectedEventArgs> Connected;

        public event EventHandler<RtspClientDisconnectedEventArgs> Disconnected;

        public event EventHandler<RtspPacketReceivedEventArgs> PacketReceived;

        public event EventHandler<RtspClientErrorEventArgs> Error;




        protected readonly RtspNetworkSession _networkSession = new RtspNetworkSession( new RtspConnection() );
        private readonly BackgroundWorker _thread = new BackgroundWorker("Rtsp - client thread");
        private RtspMediaClientConfiguration _configuration;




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

        public RtspMediaClientConfiguration Configuration
        {
            get => _configuration ?? RtspMediaClientConfiguration.Empty;
        }




        public static void RaiseEvent( RtspMediaClient client , EventArgs e )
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




        public virtual bool CanConfigure( RtspMediaClientConfiguration configuration )
        {
            if ( configuration == null || _thread.IsStarted )
            {
                return false;
            }

            // TODO: create and use a validator class
            _configuration = configuration;

            return true;
        }

        public virtual void Configure( RtspMediaClientConfiguration configuration )
        {
            ArgumentNullException.ThrowIfNull( configuration );

            if ( _thread.IsStarted )
            {
                throw new InvalidOperationException( "the client is already started" );
            }

            // TODO: create and use a validator class
            _configuration = configuration;
        }

        public bool StartCommunication()
        {
            return _thread.Start( () =>
            {
                using ( var runner = new RtspStateMachineRunner( CreateStateMachine() ) { KeepAliveInterval = Configuration.KeepAliveInterval , RetryInterval = Configuration.RetryInterval } )
                {
                    // TODO: if the server close gracefully the socket or make ::shutdown( socket , SD_RECEIVE ) the runner will stay blocked try to find a kind of ::WSAWaitForMultipleEvents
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
            // TODO: used adapter
            return new RtspStateMachine( _networkSession , Configuration );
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
