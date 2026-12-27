using System;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public sealed class ExperimentalRtspStateMachine : IDisposable
    {
        public TimeSpan IdleTime { get; private set; }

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





        public static void Run( ExperimentalRtspStateMachine stateMachine )
        {
            ArgumentNullException.ThrowIfNull( stateMachine );

            if ( stateMachine.IsCommunicationOpenedMethod.Invoke() )
            {
                if ( ! stateMachine.KeepAliveMethod.Invoke() )
                {
                    stateMachine.IdleTime = stateMachine.RetriesInterval;

                    stateMachine.CloseCommunicationMethod.Invoke();
                }
            }
            else
            {
                stateMachine.IdleTime = stateMachine.RetriesInterval;

                using var rollbacker = new ActionRollbacker();

                rollbacker.AddAction( stateMachine.CloseCommunicationMethod.Invoke );

                if ( ! stateMachine.OpenCommunicationMethod.Invoke() )
                {
                    return;
                }

                if ( ! stateMachine.OptionsMethod.Invoke() )
                {
                    return;
                }

                if ( ! stateMachine.DescribeMethod.Invoke() )
                {
                    return;
                }

                if ( ! stateMachine.SetupMethod.Invoke() )
                {
                    return;
                }

                rollbacker.AddAction( () => stateMachine.TearDownMethod.Invoke() );

                if ( ! stateMachine.PlayMethod.Invoke() )
                {
                    return;
                }

                rollbacker.RemoveActions();

                stateMachine.IdleTime = stateMachine.KeepAliveInterval;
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
