/* This project is used to test classes, it should stay empty */
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using RabbitOM.Threading;

namespace RabbitOM.Labs
{
	internal class Program
	{
		static void Main( string[] args )
		{
			

			
		}
	}
}

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
	// by definition a finite state machine used used a state to control an execution flow
	// here it's not the case, the reason come from to reduce the number of classe.
	// normally a FSM is basically a switch case binds to methods and method change the current state.
	// for instance DDD is good, but like multithreading it's introduce drawback. DDD increase the number classes. Threading introduce race conditions issues and so on.

	public class MediaRtspStateMachine : IDisposable
	{
		public required TimeSpan RetryTimeout { get; init; }
		public required TimeSpan KeepAliveTimeout { get; init; }
		public TimeSpan IdleTimeout { get; private set; }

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
			if ( IsCommunicationOpenedMethod() )
			{
				if ( KeepAliveMethod() )
				{
					return;
				}

				CloseCommunicationMethod();
				IdleTimeout = RetryTimeout;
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

				rollback.RemoveActions();
				IdleTimeout = KeepAliveTimeout;
			}
		}

		public void Dispose()
		{
			if ( IsCommunicationOpenedMethod.Invoke() )
			{
				if ( IsSetupMethod.Invoke() )
				{
					TearDownMethod.Invoke();
				}
			}

			CloseCommunicationMethod.Invoke();
		}
	}

	public class DefaultMediaRtspClient : MediaRtspClient
	{
		private readonly IRtspConnection _connection;
		private readonly MediaRtspSession _session;
        private readonly BackgroundWorker _thread;
		private MediaRtspClientConfiguration _configuration;


		public DefaultMediaRtspClient()
		{
			_connection = new RtspConnection();
			_session = new DefaultMediaRtspSession( _connection );
			_thread = new BackgroundWorker( "thread" );
		}

		public override bool IsConnected
		{
			get => _session.IsConnected;
		}

		public override bool IsCommunicationStarted
		{
			get => _thread.IsStarted;
		}

		public override bool IsCommunicationStopping
		{
			get => _thread.IsStopping;
		}

		public override IReadOnlyList<RtspTrackInfo> MediaTracks
		{
			get => _session.MediaTracks;
		}

		public override MediaRtspClientConfiguration Configuration
		{
			get => _configuration ?? MediaRtspClientConfiguration.Empty;
		}


		public override bool Configure( MediaRtspClientConfiguration configuration )
		{
			ArgumentNullException.ThrowIfNull( configuration );

			if ( _thread.IsStarted )
			{
				return true;
			}

			_configuration = configuration;

			return true;
		}

		public override bool StartCommunication()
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
			});
		}

		public override void StopCommunication()
		{
		}

		public override void StopCommunication( TimeSpan shutdownTimeout )
		{
		}

		public override void Shutdown()
		{
		}

		public override bool WaitForConnection( TimeSpan timeout )
		{
			return _connection.WaitForConnected( timeout );	// todo: use event handle instead
		}

		protected override void Dispose( bool disposing )
		{
			if ( disposing )
			{
				_session.Dispose();
				_connection.Dispose();
			}
		}


		protected virtual MediaRtspStateMachine CreateStateMachine()
		{
			/*
			 var builder = new MediaRtspStateMachineBuilder(); ????

			 */
			return new MediaRtspStateMachine()
			{
				RetryTimeout = Configuration.RetryInterval,
				KeepAliveTimeout = Configuration.KeepAliveInterval,
				IsCommunicationOpenedMethod = () => _session.IsOpened,
				CloseCommunicationMethod = () => _session.Close(),
				DescribeMethod = () => _session.Describe(),
				IsSetupMethod = () => _session.IsSetup,
				KeepAliveMethod = () => _session.KeepAlive( Configuration.KeepAliveType ),
				OpenCommunicationMethod = () => _session.Open( Configuration.Uri , Configuration.UserName , Configuration.Password , Configuration.ReceiveTimeout ),
				OptionsMethod = () => _session.Options(),
				PlayMethod = () => _session.Play(),
				TearDownMethod = () => _session.TearDown(),
				SetupMethod = () =>
				{
					var track = _session.MediaTracks
						.Where( x => StringComparer.OrdinalIgnoreCase.Equals( x.MediaType ?? string.Empty , Configuration.MediaFormat.ToString() ) )
						.First();

					if ( Configuration.DeliveryMode == RtspDeliveryMode.Udp )
					{
						return _session.Setup( track , Configuration.RtpPort );
					}

					if ( Configuration.DeliveryMode == RtspDeliveryMode.Multicast )
					{
						return _session.Setup( track , Configuration.MulticastAddress , Configuration.RtpPort , Configuration.TimeToLive );
					}

					return _session.Setup( track );
				}
			};
		}
	}
}