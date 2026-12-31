using System;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
	public sealed class MediaRtspClientConfiguration
	{
        public static MediaRtspClientConfiguration Empty { get; } = new MediaRtspClientConfiguration();


		public string Uri { get; init; }

        public string UserName { get; init; }

        public string Password { get; init; }

        public TimeSpan ReceiveTimeout { get; init; }

        public TimeSpan SendTimeout { get; init; }

        public TimeSpan RetryInterval { get; init; }

        public TimeSpan KeepAliveInterval { get; init; }

        public int RtpPort { get; init; }

        public string MulticastAddress { get; init; }

        public byte TimeToLive { get; init; }

        public RtspKeepAliveType KeepAliveType { get; init; }

        // TODO: add an enum to retrieve metadata 
        public RtspMediaFormat MediaFormat { get; init; }

        public RtspDeliveryMode DeliveryMode { get; init; }
	}
}
