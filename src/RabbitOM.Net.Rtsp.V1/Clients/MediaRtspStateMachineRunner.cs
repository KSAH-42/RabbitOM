using System;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public class MediaRtspStateMachineRunner : IDisposable
	{
		private readonly IStateMachine _stateMachine;

		public MediaRtspStateMachineRunner( IStateMachine stateMachine )
		{
			ArgumentNullException.ThrowIfNull( stateMachine );
			_stateMachine = stateMachine;
		}

		public required TimeSpan RetryInterval { get; init; }
		public required TimeSpan KeepAliveInterval { get; init; }
		public TimeSpan IdleTimeout { get; protected set; }

		public virtual void Run()
		{
			// by definition a finite state machine used used a state to control an execution flow
			// here it's not the case, the reason come from to reduce the number of classe.
			// normally a FSM is basically a switch case binds to methods and method change the current state.
			// for instance DDD is good but it introduce a lot of classes to make the software more modular and make it more flexible
			// use the rollbacker to add custom action to execute when something bad just happens

			using var rollBacker = new ActionRollbacker();

			rollBacker.AddAction( _stateMachine.Close );

			if ( _stateMachine.IsOpened )
			{
				if ( _stateMachine.KeepAlive() )
				{
					rollBacker.RemoveActions();
				}
				else
				{
					IdleTimeout = RetryInterval;
				}
			}
			else
			{
				IdleTimeout = RetryInterval;

				if ( ! _stateMachine.Open() )
				{
					return;
				}

				if ( ! _stateMachine.Options() )
				{
					return;
				}

				if ( ! _stateMachine.Describe() )
				{
					return;
				}

				if ( ! _stateMachine.Setup() )
				{
					return;
				}

				rollBacker.AddAction( _stateMachine.TearDown );

				if ( ! _stateMachine.Play() )
				{
					return;
				}

				IdleTimeout = KeepAliveInterval;

				rollBacker.RemoveActions();
			}
		}

		public void Dispose()
		{
			Dispose( true );
			GC.SuppressFinalize( this );
		}

		protected virtual void Dispose( bool disposing )
		{
			if ( _stateMachine.IsOpened && _stateMachine.IsSetup )
			{
				_stateMachine.TearDown();
			}

			_stateMachine.Close();
		}
	}
}
