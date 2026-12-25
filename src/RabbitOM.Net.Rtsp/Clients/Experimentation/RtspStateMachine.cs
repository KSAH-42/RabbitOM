using System;
using System.Collections.Generic;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public sealed class RtspStateMachine : IDisposable
    {
        public TimeSpan IdleTime { get; private set; }
        public required TimeSpan RetriesInterval { get; init; }
        public required TimeSpan KeepAliveInterval { get; init; }
        public required RtspStateMethod<bool> IsCommunicationOpenedMethod { get; init; }
        public required RtspStateMethod<bool> OpenCommunicationMethod { get; init; }
        public required RtspStateMethod<bool> OptionsMethod { get; init; }
        public required RtspStateMethod<bool> DescribeMethod { get; init; }
        public required RtspStateMethod<bool> SetupMethod { get; init; }
        public required RtspStateMethod<bool> PlayMethod { get; init; }
        public required RtspStateMethod<bool> HeartBeatMethod { get; init; }
        public required RtspStateMethod<bool> TearMethod { get; init; }
        public required RtspStateMethod CloseCommunicationMethod { get; init; }

        public void Run()
        {
            if ( IsCommunicationOpenedMethod.Invoke() )
            {
                if ( HeartBeatMethod.Invoke() )
                {
                    return;
                }

                IdleTime = RetriesInterval;

                CloseCommunicationMethod.Invoke();
            }
            else
            {
                IdleTime = RetriesInterval;

                using var rollbacker = new ActionRollbacker();

                rollbacker.AddAction( () => CloseCommunicationMethod.Invoke() );

                if ( ! OpenCommunicationMethod.Invoke() )
                {
                    return;
                }

                if ( ! OptionsMethod.Invoke() )
                {
                    return;
                }

                if ( ! DescribeMethod.Invoke() )
                {
                    return;
                }

                if ( ! SetupMethod.Invoke() )
                {
                    return;
                }

                rollbacker.AddAction( () => TearMethod.Invoke() );

                if ( ! PlayMethod.Invoke() )
                {
                    return;
                }

                rollbacker.RemoveActions();

                IdleTime = KeepAliveInterval;
            }
        }

        public void Dispose()
        {
            if ( IsCommunicationOpenedMethod.Invoke() )
            {
                CloseCommunicationMethod.Invoke();
            }
        }
    }
}
