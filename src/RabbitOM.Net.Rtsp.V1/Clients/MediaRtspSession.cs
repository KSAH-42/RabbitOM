
using System;
using System.Collections.Generic;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public abstract class MediaRtspSession : IDisposable
	{
		public abstract IReadOnlyDictionary<Guid,RtspTrackInfo> MediaTracks { get; }
		public abstract bool IsOpened { get; }
		public abstract bool IsConnected { get; }
		public abstract bool IsSetup { get; }


		public abstract void EnsureSetup();
		public abstract void EnsurePlay();
		public abstract bool Open( string uri , string userName , string password , TimeSpan timeout );
		public abstract bool Options();
		public abstract bool Describe();
		public abstract bool Setup( RtspTrackInfo track );
		public abstract bool Setup( RtspTrackInfo track , int port );
		public abstract bool Setup( RtspTrackInfo track , string multicastAddress , int port , byte ttl );
		public abstract bool Play();
		public abstract bool TearDown();
		public abstract bool KeepAlive( RtspKeepAliveType type );
		public abstract void Close();
		public abstract void Abort();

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
