using System;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    using RabbitOM.Threading;
	
    public class MediaRtspClient : IDisposable
    {
        public event EventHandler<RtspClientCommunicationStartedEventArgs> CommunicationStarted;

        public event EventHandler<RtspClientCommunicationStoppedEventArgs> CommunicationStopped;

        public event EventHandler<RtspClientConnectedEventArgs> Connected;

        public event EventHandler<RtspClientDisconnectedEventArgs> Disconnected;

        public event EventHandler<RtspPacketReceivedEventArgs> PacketReceived;

        public event EventHandler<RtspClientErrorEventArgs> Error;






        private readonly RtspConnection _connection;

        private readonly BackgroundWorker _worker;

        private MediaRtspClientConfiguration _configuration;







        public MediaRtspClient()
        {
            _connection = new RtspConnection();
            _worker = new BackgroundWorker("Rtsp - client thread");
        }






        public MediaRtspClientConfiguration Configuration
        {
            get => _configuration ?? MediaRtspClientConfiguration.Empty;
        }

        public bool IsConnected
        {
            get => _connection.IsConnected;
        }

        public bool IsCommunicationStarted
        {
            get => _worker.IsStarted;
        }

        public bool IsCommunicationStopping
        {
            get => _worker.IsStopping;
        }







        public bool Configure( MediaRtspClientConfiguration configuration )
        {
            ArgumentNullException.ThrowIfNull( configuration );

            if ( _worker.IsStarted )
            {
                return false;
            }

            _configuration = configuration;

            return true;
        }

        public bool StartCommunication()
        {
            return _worker.Start( () =>
            {
                using ( var stateMachine = CreateStateMachine() )
                {
                    while ( _worker.CanContinue( stateMachine.IdleTimeout ) )
                    {
                        stateMachine.Run();
                    }
                }
            } );
        }

        public void StopCommunication()
        {
            _worker.Stop();
        }

        public void StopCommunication( TimeSpan shutdownTimeout )
        {
            throw new NotImplementedException();
        }

        public void Shutdown()
        {
            _worker.Shutdown();
        }

        public bool WaitForConnected( TimeSpan timeout )
        {
            return _connection.WaitForConnected( timeout );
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
                _connection.Dispose();
            }
        }

        protected RtspStateMachine CreateStateMachine()
        {
            return new MediaRtspStateMachine()
            {
                IsCommunicationOpenedMethod = HandleIsCommunicationOpened,
                OpenCommunicationMethod = HandleOpenCommunication,
                CloseCommunicationMethod = HandleCloseCommunication,
                OptionsMethod = HandleOptions,
                DescribeMethod = HandleDescribe,
                SetupMethod = HandleSetup,
                PlayMethod = HandlePlay,
                TearDownMethod = HandleTearDown,
                KeepAliveMethod = Configuration.KeepAliveType == RtspKeepAliveType.Options ? HandleOptions : Configuration.KeepAliveType == RtspKeepAliveType.GetParameter ? HandleGetParameter : HandleSetParameter,
                RetriesInterval = Configuration.RetriesInterval,
                KeepAliveInterval = Configuration.KeepAliveInterval,
            };
        }



        private bool HandleIsCommunicationOpened()
        {
            return false;
        }

        private bool HandleOpenCommunication()
        {
            return false;
        }

        private void HandleCloseCommunication()
        {
        }

        private bool HandleOptions()
        {
            return false;
        }

        private bool HandleDescribe()
        {
            return false;
        }

        private bool HandleSetup()
        {
            return false;
        }

        private bool HandlePlay()
        {
            return false;
        }

        private bool HandleTearDown()
        {
            return false;
        }

        private bool HandleGetParameter()
        {
            return false;
        }

        private bool HandleSetParameter()
        {
            return false;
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
