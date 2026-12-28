using System;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public abstract class RtspStateMachine : IDisposable
    {
        public TimeSpan IdleTimeout { get; protected set; }

        public required TimeSpan RetriesInterval { get; init; }

        public required TimeSpan KeepAliveInterval { get; init; }

        public required Func<bool> IsCommunicationOpenedMethod { get; init; }

        public required Func<bool> OpenCommunicationMethod { get; init; }

        public required Func<bool> OptionsMethod { get; init; }

        public required Func<bool> DescribeMethod { get; init; }

        public required Func<bool> SetupMethod { get; init; }

        public required Func<bool> PlayMethod { get; init; }

        public required Func<bool> KeepAliveMethod { get; init; }

        public required Func<bool> TearDownMethod { get; init; }

        public required Action CloseCommunicationMethod { get; init; }




        public abstract void Run();

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected virtual void Dispose( bool disposing )
        {
        }
    }
}
