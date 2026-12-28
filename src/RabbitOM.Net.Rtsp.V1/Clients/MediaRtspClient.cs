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

        private readonly BackgroundWorker _thread;

        private MediaRtspClientConfiguration _configuration;







        public MediaRtspClient()
        {
            _connection = new RtspConnection();
            _thread = new BackgroundWorker("Rtsp - client thread");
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
            get => _thread.IsStarted;
        }

        public bool IsCommunicationStopping
        {
            get => _thread.IsStopping;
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
                using ( var stateMachine = CreateStateMachine() )
                {
                    while ( _thread.CanContinue( stateMachine.IdleTimeout ) )
                    {
                        stateMachine.Run();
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
                HandleAbort();
            }

            _thread.Stop();
        }

        public void Shutdown()
        {
            _thread.Shutdown();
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
            return _connection.IsConnected;
        }

        private bool HandleOpenCommunication()
        {
            return _connection.TryOpen( Configuration.Uri);
        }

        private void HandleCloseCommunication()
        {
            _connection.Dispose();
        }

        private void HandleAbort()
        {
        }

        private bool HandleOptions()
        {
            return _connection.Options().Invoke().Succeed;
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
