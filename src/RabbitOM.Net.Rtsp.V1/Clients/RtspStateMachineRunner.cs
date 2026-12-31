using System;
using System.Diagnostics;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public sealed class RtspStateMachineRunner : IDisposable
	{
		private readonly IStateMachine _stateMachine;



		public RtspStateMachineRunner( IStateMachine stateMachine )
		{
			ArgumentNullException.ThrowIfNull( stateMachine );

			_stateMachine = stateMachine;
		}



		public required TimeSpan RetryInterval { get; init; }

		public required TimeSpan KeepAliveInterval { get; init; }

		public TimeSpan IdleTimeout { get; private set; }



		public void Run()
		{
			// normally a FSM is basically a switch case binds to methods and invoked depending to the current state.
			// here i do something different to reduce the number of classes
			// for instance DDD is good but it introduce but like any other patterns it's has drawbacks. it's introduce a lot of classes to make the software more modular and make it more flexible. but it's provide more cleaner implementation.
			// Like multithread solve problems but introduce new challenges. That's the same thing of design pattern solve problems but introduce drawbacks.
			// just below: use the rollbacker to add custom action to execute when something bad just happens

			using var rollBacker = new ActionRollbacker();

			rollBacker.PushAction( _stateMachine.Close );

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

				rollBacker.PushAction( _stateMachine.TearDown );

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
			if ( _stateMachine.IsSetup )
			{
				Debug.Assert( _stateMachine.IsOpened );

				_stateMachine.TearDown();
			}

			_stateMachine.Close();
		}
	}
}
