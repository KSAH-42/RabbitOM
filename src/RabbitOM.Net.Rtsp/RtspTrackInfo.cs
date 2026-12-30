using System;

namespace RabbitOM.Net.Rtsp
{
    public sealed class RtspTrackInfo
    {
        public static readonly RtspTrackInfo Empty = new RtspTrackInfo();




        private RtspTrackInfo()
        {
        }

        public RtspTrackInfo( Guid uniqueId , byte payloadType, string encoder, uint clockRate, string controlUri, string profileId, string sps, string pps, string vps , string mediaType)
        {
            UniqueId    = uniqueId;
            PayloadType = payloadType;
            ClockRate   = clockRate;
            Encoder     = encoder ?? string.Empty;
            ControlUri  = controlUri ?? string.Empty;
            ProfileId   = profileId ?? string.Empty;
            SPS         = sps ?? string.Empty;
            PPS         = pps ?? string.Empty;
            VPS         = vps ?? string.Empty;
            MediaType   = mediaType ?? string.Empty;
        }



        public Guid UniqueId { get; }

        public byte PayloadType { get; }

        public string Encoder { get; }

        public uint ClockRate { get; }

        public string ControlUri { get; }

        public string ProfileId { get; }

        public string SPS { get; }

        public string PPS { get; }

        public string VPS { get; }

        public string MediaType { get; }




        public static RtspTrackInfo NewVideoTrackInfo(byte payloadType, string encoder, uint clockRate, string controlUri, string profileId, string sps, string pps, string vps)
        {
            return new RtspTrackInfo( Guid.NewGuid() , payloadType, encoder, clockRate, controlUri, profileId, sps, pps, vps , "video" );
        }

        public static RtspTrackInfo NewAudioTrackInfo(byte payloadType, string encoder, uint clockRate, string controlUri, string profileId)
        {
            return new RtspTrackInfo( Guid.NewGuid() , payloadType, encoder, clockRate, controlUri, profileId, string.Empty, string.Empty, string.Empty , "audio" );
        }




        public bool TryValidate()
        {
            if ( ! string.IsNullOrWhiteSpace( Encoder ) )
            {
                return false;
            }

            if ( ! string.IsNullOrWhiteSpace( ControlUri ) )
            {
                return false;
            }

            return ClockRate > 0;
        }
    }
}
