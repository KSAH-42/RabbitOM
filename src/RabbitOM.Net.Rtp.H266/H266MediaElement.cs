using System;
using System.Collections.Generic;

namespace RabbitOM.Net.Rtp.H266
{
    public class H266MediaElement : RtpMediaElement
    {
        public H266MediaElement( byte[] buffer , byte[] startCodePrefix , byte[] vps , byte[] sps , byte[] pps ) : base ( buffer )
        {
            ArgumentNullException.ThrowIfNull( buffer );
            ArgumentNullException.ThrowIfNull( startCodePrefix );
            ArgumentNullException.ThrowIfNull( vps );
            ArgumentNullException.ThrowIfNull( sps );
            ArgumentNullException.ThrowIfNull( pps );

            StartCodePrefix = startCodePrefix.Length > 0 ? startCodePrefix : throw new ArgumentException( nameof( startCodePrefix ) );
            VPS = vps.Length > 0 ? vps : throw new ArgumentException( nameof( vps ) );
            SPS = sps.Length > 0 ? sps : throw new ArgumentException( nameof( sps ) );
            PPS = pps.Length > 0 ? pps : throw new ArgumentException( nameof( pps ) );
        }


        public byte[] StartCodePrefix { get; }

        public byte[] VPS { get; }

        public byte[] SPS { get; }

        public byte[] PPS { get; }


        public byte[] CreateExtraParameters()
        {
            var result = new List<byte>( 50 );

            result.AddRange( StartCodePrefix );
            result.AddRange( VPS );
            result.AddRange( StartCodePrefix );
            result.AddRange( SPS );
            result.AddRange( StartCodePrefix );
            result.AddRange( PPS );

            return result.ToArray();
        }
    }
}