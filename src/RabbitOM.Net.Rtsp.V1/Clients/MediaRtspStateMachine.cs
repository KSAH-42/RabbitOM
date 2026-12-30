// by definition a finite state machine used used a state to control an execution flow
// here it's not the case, the reason come from to reduce the number of classe.
// normally a FSM is basically a switch case binds to methods and method change the current state.
// for instance DDD is good but it introduce a lot of classes
using System;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public class MediaRtspStateMachine : IDisposable
	{
		public TimeSpan IdleTimeout { get; protected set; }
		public required TimeSpan RetryTimeout { get; init; }
		public required TimeSpan KeepAliveTimeout { get; init; }
		public required Func<bool> IsSetupMethod { get; init; }
		public required Func<bool> IsCommunicationOpenedMethod { get; init; }
		public required Func<bool> OpenCommunicationMethod { get; init; }
		public required Action CloseCommunicationMethod { get; init; }
		public required Func<bool> OptionsMethod { get; init; }
		public required Func<bool> DescribeMethod { get; init; }
		public required Func<bool> SetupMethod { get; init; }
		public required Func<bool> PlayMethod { get; init; }
		public required Func<bool> TearDownMethod { get; init; }
		public required Func<bool> KeepAliveMethod { get; init; }





		public virtual void Run()
		{
			try
			{
				if ( IsCommunicationOpenedMethod() )
				{
					if ( KeepAliveMethod() )
					{
						return;
					}

					IdleTimeout = RetryTimeout;

					CloseCommunicationMethod();
				}
				else
				{
					IdleTimeout = RetryTimeout;

					if ( ! OpenCommunicationMethod() )
					{
						return;
					}

					var rollback = new ActionRollbacker();

					rollback.AddAction( CloseCommunicationMethod );

					if ( ! OptionsMethod() )
					{
						return;
					}

					if ( ! DescribeMethod() )
					{
						return;
					}

					if ( ! SetupMethod() )
					{
						return;
					}

					rollback.AddAction( () => TearDownMethod() );

					if ( ! PlayMethod() )
					{
						return;
					}

					IdleTimeout = KeepAliveTimeout;

					rollback.RemoveActions();
				}
			}
			catch( Exception ex )
			{
				OnException( ex );
			}
		}

		public void Dispose()
		{
			Dispose( true );
			GC.SuppressFinalize( this );
		}

		protected virtual void Dispose( bool disposing )
		{
			if ( IsCommunicationOpenedMethod() )
			{
				if ( IsSetupMethod() )
				{
					TearDownMethod();
				}
			}

			CloseCommunicationMethod();
		}

		protected virtual void OnException( Exception ex )
		{
			 CloseCommunicationMethod();
		}
	}
}
