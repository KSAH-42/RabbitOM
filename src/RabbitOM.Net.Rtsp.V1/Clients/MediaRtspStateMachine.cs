// by definition a finite state machine used used a state to control an execution flow
// here it's not the case, the reason come from to reduce the number of classe.
// normally a FSM is basically a switch case binds to methods and method change the current state.
// for instance DDD is good but it introduce a lot of classes
using System;
using System.Collections.Generic;
using System.Linq;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
	public sealed class MediaRtspStateMachine : IStateMachine
	{
		private readonly MediaRtspNetworkSession _session;
		private readonly MediaRtspClientConfiguration _configuration;



		public MediaRtspStateMachine( MediaRtspNetworkSession session , MediaRtspClientConfiguration configuration )
		{
			ArgumentNullException.ThrowIfNull( session );
			ArgumentNullException.ThrowIfNull( configuration );

			_session = session;
			_configuration = configuration;
		}



		public bool IsOpened
		{
			get => _session.IsOpened;
		}

		public bool IsConnected
		{
			get => _session.IsConnected;
		}

		public bool IsSetup
		{
			get => _session.IsSetup;
		}



		public bool Open()
		{
			return _session.Open( _configuration.Uri , _configuration.UserName , _configuration.Password , _configuration.ReceiveTimeout );
		}

		public bool Options()
		{
			return _session.Options();
		}

		public bool Describe()
		{
			return _session.Describe();
		}

		public bool Setup()
		{
			var track = MediaRtspNetworkSession.SelectTrack( _session.MediaTracks.Values , _configuration.MediaFormat.ToString() );

			if ( track == null )
			{
				return false;
			}

			if ( _configuration.DeliveryMode == RtspDeliveryMode.Udp )
			{
				return _session.Setup( track , _configuration.RtpPort );
			}

			if ( _configuration.DeliveryMode == RtspDeliveryMode.Multicast )
			{
				return _session.Setup( track , _configuration.MulticastAddress , _configuration.RtpPort , _configuration.TimeToLive );
			}

			return _session.Setup( track );
		}

		public bool Play()
		{
			return _session.Play();
		}

		public bool KeepAlive()
		{
			return _session.KeepAlive( _configuration.KeepAliveType );
		}

		public void TearDown()
		{
			_session.TearDown();
		}

		public void Close()
		{
			_session.Close();
		}

		public void Abort()
		{
			_session.Abort();
		}

		public void Dispose()
		{
			_session.Dispose();
		}
	}
}
