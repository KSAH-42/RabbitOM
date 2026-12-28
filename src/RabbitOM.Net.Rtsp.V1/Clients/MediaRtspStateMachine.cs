using System;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public sealed class MediaRtspStateMachine : RtspStateMachine
    {
        public override void Run()
        {
            if ( IsCommunicationOpenedMethod.Invoke() )
            {
                if ( ! KeepAliveMethod.Invoke() )
                {
                    IdleTimeout = RetriesInterval;

                    CloseCommunicationMethod.Invoke();
                }
            }
            else
            {
                IdleTimeout = RetriesInterval;

                using var rollbacker = new ActionRollbacker();

                rollbacker.AddAction( CloseCommunicationMethod.Invoke );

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

                rollbacker.AddAction( () => TearDownMethod.Invoke() );

                if ( ! PlayMethod.Invoke() )
                {
                    return;
                }

                rollbacker.RemoveActions();

                IdleTimeout = KeepAliveInterval;
            }
        }





        protected override void Dispose( bool disposing )
        {
            if ( disposing )
            {
                if ( IsCommunicationOpenedMethod.Invoke() )
                {
                    CloseCommunicationMethod.Invoke();
                }
            }
        }
    }
}
