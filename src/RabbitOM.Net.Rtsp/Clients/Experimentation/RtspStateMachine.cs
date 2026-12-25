using System;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public sealed class RtspStateMachine : IDisposable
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





        public static void Run( RtspStateMachine stateMachine )
        {
            ArgumentNullException.ThrowIfNull( stateMachine );

            if ( stateMachine.IsCommunicationOpenedMethod() )
            {
                if ( stateMachine.KeepAliveMethod() )
                {
                    return;
                }

                stateMachine.IdleTime = stateMachine.RetriesInterval;

                stateMachine.CloseCommunicationMethod();
            }
            else
            {
                stateMachine.IdleTime = stateMachine.RetriesInterval;

                using var rollbacker = new ActionRollbacker();

                rollbacker.AddAction( stateMachine.CloseCommunicationMethod );

                if ( ! stateMachine.OpenCommunicationMethod() )
                {
                    return;
                }

                if ( ! stateMachine.OptionsMethod() )
                {
                    return;
                }

                if ( ! stateMachine.DescribeMethod() )
                {
                    return;
                }

                if ( ! stateMachine.SetupMethod() )
                {
                    return;
                }

                rollbacker.AddAction( () => stateMachine.TearDownMethod() );

                if ( ! stateMachine.PlayMethod() )
                {
                    return;
                }

                rollbacker.RemoveActions();

                stateMachine.IdleTime = stateMachine.KeepAliveInterval;
            }
        }




        

        public void Dispose()
        {
            if ( IsCommunicationOpenedMethod() )
            {
                CloseCommunicationMethod();
            }
        }
    }
}
