using System;
using System.Diagnostics;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
	public sealed class RtspStateMachine : IStateMachine
	{
		private readonly RtspNetworkSession _networkSession;
		private readonly RtspMediaClientConfiguration _configuration;
		private bool _isSetup;
		private bool _isPlaying;



		public RtspStateMachine( RtspNetworkSession networkSession , RtspMediaClientConfiguration configuration )
		{
			ArgumentNullException.ThrowIfNull( networkSession );
			ArgumentNullException.ThrowIfNull( configuration );

			_networkSession = networkSession;
			_configuration = configuration;
		}



		public bool IsOpened
		{
			get => _networkSession.IsOpened;
		}

		public bool IsSetup
		{
			get => _isSetup;
		}

		public bool IsPlaying
		{
			get => _isPlaying;
		}



		public bool Open()
		{
			return _networkSession.Open( _configuration.Uri , _configuration.UserName , _configuration.Password , _configuration.ReceiveTimeout );
		}

		public bool Options()
		{
			return _networkSession.Options();
		}

		public bool Describe()
		{
			return _networkSession.Describe();
		}

		public bool Setup()
		{
			var track = RtspNetworkSession.SelectTrack( _networkSession.MediaTracks.Values , _configuration.MediaFormat.ToString() );

			if ( track == null )
			{
				return false;
			}

			Debug.Assert( ! _isPlaying );
			Debug.Assert( ! _isSetup );

			switch( _configuration.DeliveryMode )
			{
				case RtspDeliveryMode.Udp:
					_isSetup = _networkSession.Setup( track , _configuration.RtpPort );
					break;

				case RtspDeliveryMode.Multicast:
					_isSetup = _networkSession.Setup( track , _configuration.MulticastAddress , _configuration.RtpPort , _configuration.TimeToLive );
					break;

				default:
				   _isSetup = _networkSession.Setup( track );
					break;
			}

			return _isSetup;
		}

		public bool Play()
		{
			Debug.Assert( _isSetup );
			Debug.Assert( ! _isPlaying );

			return ( _isPlaying = _networkSession.Play() );
		}

		public bool KeepAlive()
		{
			return _networkSession.KeepAlive( _configuration.KeepAliveType );
		}

		public void TearDown()
		{
			_networkSession.TearDown();
		}

		public void Abort()
		{
			_networkSession.Abort();
		}

		public void Close()
		{
			_networkSession.Close();
		}

		public void Dispose()
		{
			_networkSession.Dispose();
		}
	}
}
