using System;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    // l'implementation précédente utilise des handlers
    // pour réduire le nombre de classe, mais une machine a été
    // utilise des states ce qui fait beaucoup de classes.
    // comme le ddd, certains patterns on des qualités et introduises d'autre pb
    // comme le multhreading, le multithreading résoud de gros problèmes mais fait apparaitre de nouveaux challenges
    // le ddd est l'approche moderne pour faire du code clean et du code maintenable et réduire l'effort, mais ca s'introduit plus de classes que prévus.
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
