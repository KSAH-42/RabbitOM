using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;
using System.Linq;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
	using RabbitOM.Net.Rtsp.Headers;
	using RabbitOM.Net.Sdp;

	public sealed class RtspNetworkSession : IDisposable
	{
		private readonly Lock _lock;
		private readonly IRtspConnection _connection;
		private ImmutableDictionary<Guid,RtspTrackInfo> _tracks;
		private RtspTrackInfo _selectedTrack;
		private string _sessionId;






		public RtspNetworkSession( IRtspConnection connection )
		{
			ArgumentNullException.ThrowIfNull( connection );

			_lock = new Lock();
			_connection = connection;
		}






		public bool IsOpened
		{
			get
			{
				return _connection.IsOpened;
			}
		}

		public bool IsConnected
		{
			get
			{
				return _connection.IsConnected;
			}
		}

		public string SessionId
		{
			get
			{
				lock ( _lock )
				{
					return _sessionId;
				}
			}
		}

		public RtspTrackInfo SelectedTrack
		{
			get
			{
				lock ( _lock )
				{
					return _selectedTrack;
				}
			}
		}

		public IReadOnlyDictionary<Guid,RtspTrackInfo> MediaTracks
		{
			get
			{
				lock ( _lock )
				{
					return _tracks ?? ImmutableDictionary<Guid,RtspTrackInfo>.Empty;
				}
			}
		}






		public static IEnumerable<RtspTrackInfo> CreateTracksFrom( string sdp )
		{
			if ( ! SessionDescription.TryParse( sdp , out var descriptor ) )
			{
				yield break;
			}

			foreach ( var mediaDescription in descriptor.MediaDescriptions )
			{
				var mediaTrack = new MediaTrack( Guid.NewGuid() )
				{
					ControlUri = mediaDescription.Attributes.FindByName( AttributeNames.Control )?.Value ?? string.Empty,
					Address = mediaDescription.Connection.Address,
					Port = mediaDescription.Port,
				};

				if ( RtpMapAttributeValue.TryParse( mediaDescription.Attributes.FindByName( AttributeNames.RTPMap )?.Value, out var rtpMap ) )
				{
					mediaTrack.RtpMap.CopyFrom(rtpMap);
				}

				if ( FormatAttributeValue.TryParse( mediaDescription.Attributes.FindByName( AttributeNames.FormatPayload ) ?.Value, out var formatPayload ) )
				{
					mediaTrack.Format.CopyFrom(formatPayload);
				}

				yield return new RtspTrackInfo( mediaTrack.UniqueId , mediaTrack.RtpMap.PayloadType , mediaTrack.RtpMap.Encoding , mediaTrack.RtpMap.ClockRate , mediaTrack.ControlUri , mediaTrack.Format.ProfileLevelId , mediaTrack.Format.SPS , mediaTrack.Format.PPS , mediaTrack.Format.VPS , mediaDescription.Type.ToString() );
			}
		}

		public static RtspTrackInfo SelectTrack( IEnumerable<RtspTrackInfo> tracks , string mediaType )
		{
			ArgumentNullException.ThrowIfNull( tracks );
			ArgumentNullException.ThrowIfNullOrWhiteSpace( mediaType );

			return tracks.FirstOrDefault( track => StringComparer.OrdinalIgnoreCase.Equals( track.MediaType ?? string.Empty , mediaType ?? string.Empty ) );
		}






		public void EnsureSetup()
		{
			if ( ! string.IsNullOrWhiteSpace( _sessionId ) )
			{
				throw new InvalidOperationException( "the session id is already been set" );
			}

			if ( _tracks == null || _tracks.Count == 0 )
			{
				throw new InvalidOperationException( "not tracks available. Describe request should be initiated before." );
			}
		}

		public void EnsurePlay()
		{
			if ( string.IsNullOrWhiteSpace( _sessionId ) )
			{
				throw new InvalidOperationException( "no session id has been returns from the server. Ensure that a setup request has been initiated" );
			}
		}

		public bool Open( string uri , string userName , string password , TimeSpan timeout )
		{
			ArgumentNullException.ThrowIfNullOrWhiteSpace( uri );
			ArgumentOutOfRangeException.ThrowIfEqual( true , string.IsNullOrWhiteSpace( userName ) && ! string.IsNullOrWhiteSpace( password ) );
			ArgumentOutOfRangeException.ThrowIfEqual( timeout , TimeSpan.MinValue );
			ArgumentOutOfRangeException.ThrowIfEqual( timeout , TimeSpan.MaxValue );

			return _connection.TryOpen( uri , userName , password , timeout );
		}

		public bool Options()
		{
			var result = _connection.Options().Invoke();

            return result?.Succeed ?? false;
		}

		public bool Describe()
		{
			var result = _connection.Describe().Invoke();

            if ( result == null || ! result.Succeed )
            {
                return false;
            }

			_tracks = CreateTracksFrom( result.Response.GetBody() ).ToImmutableDictionary( element => element.UniqueId , element => element );

			Debug.Assert( _tracks != null );

			return _tracks.Any();
		}

		public bool Setup( RtspTrackInfo track )
		{
			ArgumentNullException.ThrowIfNull( track );

			var result = _connection.Setup()
                .As<SetupRtspInvoker>().SetDeliveryMode( RtspDeliveryMode.Tcp )
                .As<SetupRtspInvoker>().SetTrackUri( track.ControlUri )
                .Invoke();

			if ( result == null || ! result.Succeed )
			{
				return false;
			}

			if ( ! TransportRtspHeader.IsInterleavedTransport( result.Response.GetHeader<TransportRtspHeader>() ) )
			{
				OnWarning( "Interleaved transport expected" );
			}

			lock ( _lock )
			{
				_sessionId = result.Response.GetHeaderSessionId();
				_selectedTrack = ! string.IsNullOrWhiteSpace( _sessionId ) ? track : null;
				return _selectedTrack != null;
			}
		}

		public bool Setup( RtspTrackInfo track , int port )
		{
			ArgumentNullException.ThrowIfNull( track );
			ArgumentOutOfRangeException.ThrowIfLessThanOrEqual( port , 0 );

			var result = _connection.Setup()
                .As<SetupRtspInvoker>().SetDeliveryMode( RtspDeliveryMode.Udp )
				.As<SetupRtspInvoker>().SetTrackUri( track.ControlUri )
				.As<SetupRtspInvoker>().SetUnicastPort( port )
                .Invoke();

			if ( result == null || ! result.Succeed )
			{
				return false;
			}

			if ( ! TransportRtspHeader.IsUdpTransport( result.Response.GetHeader<TransportRtspHeader>() ) )
			{
				OnWarning( "UDP transport expected" );
			}

			lock ( _lock )
			{
				_sessionId = result.Response.GetHeaderSessionId();
				_selectedTrack = ! string.IsNullOrWhiteSpace( _sessionId ) ? track : null;
				return _selectedTrack != null;
			}
		}

		public bool Setup( RtspTrackInfo track , string multicastAddress , int port , byte ttl )
		{
			ArgumentNullException.ThrowIfNull( track );
			ArgumentNullException.ThrowIfNullOrWhiteSpace( multicastAddress );
			ArgumentOutOfRangeException.ThrowIfLessThanOrEqual( port , 0 );

			var result = _connection.Setup()
                .As<SetupRtspInvoker>().SetDeliveryMode( RtspDeliveryMode.Multicast )
				.As<SetupRtspInvoker>().SetTrackUri( track.ControlUri )
				.As<SetupRtspInvoker>().SetMulticastAddress( multicastAddress )
				.As<SetupRtspInvoker>().SetMulticastPort( port )
				.As<SetupRtspInvoker>().SetMulticastTTL( ttl )
                .As<SetupRtspInvoker>().SetTrackUri( track.ControlUri )
                .Invoke();

			if ( result == null || ! result.Succeed )
			{
				return false;
			}

			if ( ! TransportRtspHeader.IsMulticastTransport( result.Response.GetHeader<TransportRtspHeader>() ) )
			{
				OnWarning( "multicast transport expected" );
			}

			lock ( _lock )
			{
				_sessionId = result.Response.GetHeaderSessionId();
				_selectedTrack = ! string.IsNullOrWhiteSpace( _sessionId ) ? track : null;
				return _selectedTrack != null;
			}
		}

		public bool Play()
		{
			var result = _connection.Play().As<PlayRtspInvoker>().SetSessionId( _sessionId ).Invoke();

			return result?.Succeed ?? false;
		}

		public bool TearDown()
		{
			var result = _connection.TearDown().As<TearDownRtspInvoker>().SetSessionId( _sessionId ).Invoke();

			return result?.Succeed ?? false;
		}

		public bool KeepAlive( RtspKeepAliveType type )
		{
			var result = _connection.KeepAlive( type ).As<KeepAliveRtspInvoker>().SetSessionId( _sessionId ).Invoke();

			return result?.Succeed ?? false;
		}

		public bool WaitForConnection( TimeSpan timeout )
		{
			return _connection.WaitForConnection( timeout );
		}

		public void Close()
		{
			_connection.Close();
			ClearInternals();
		}

		public void Abort()
		{
			_connection.Abort();
			ClearInternals();
		}

		public void Dispose()
		{
			_connection.Dispose();
			ClearInternals();
		}

		private void ClearInternals()
		{
			lock ( _lock )
			{
				_tracks = null;
				_selectedTrack = null;
				_sessionId = null;
			}
		}

		private void OnWarning( string message )
		{
			Debug.WriteLine( $"RabbitOM.Net.Rtsp warning: {message}" );
		}
	}
}
