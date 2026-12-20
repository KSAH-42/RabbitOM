using System;
using System.Collections.Generic;

namespace RabbitOM.Net.Rtp.H264
{
    public sealed class H264MediaElement : RtpMediaElement , IExtraParameters
    {
        public H264MediaElement( byte[] buffer , byte[] startCodePrefix , byte[] sps , byte[] pps ) : base ( buffer )
        {
            ArgumentNullException.ThrowIfNull( buffer );
            ArgumentNullException.ThrowIfNull( startCodePrefix );
            ArgumentNullException.ThrowIfNull( sps );
            ArgumentNullException.ThrowIfNull( pps );

            StartCodePrefix = startCodePrefix.Length > 0 ? startCodePrefix : throw new ArgumentException( nameof( startCodePrefix ) );
            SPS = sps.Length > 0 ? sps : throw new ArgumentException( nameof( sps ) );
            PPS = pps.Length > 0 ? pps : throw new ArgumentException( nameof( pps ) );
        }






        public byte[] StartCodePrefix { get; }

        public byte[] SPS { get; }

        public byte[] PPS { get; }






        public byte[] GetExtraParameters()
        {
            var result = new List<byte>( 50 );

            result.AddRange( StartCodePrefix );
            result.AddRange( SPS );
            result.AddRange( StartCodePrefix );
            result.AddRange( PPS );

            return result.ToArray();
        }
    }
}