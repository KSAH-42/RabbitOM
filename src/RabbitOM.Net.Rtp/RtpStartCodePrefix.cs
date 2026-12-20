using System;

namespace RabbitOM.Net.Rtp
{
    public sealed class RtpStartCodePrefix
    {
        private RtpStartCodePrefix( byte[] value ) => Value = value;


        public static RtpStartCodePrefix ThreeBytes { get; } = new RtpStartCodePrefix( new byte[] { 0x00 , 0x00 , 0x01 } );

        public static RtpStartCodePrefix FourBytes { get; } = new RtpStartCodePrefix( new byte[] { 0x00 , 0x00 , 0x00 , 0x01 } );

        public byte[] Value { get; }


        // use static methods to allow params RtpStartCodePrefix[] startCodes

        public static byte[] EnsureNoPrefix( byte[] buffer , RtpStartCodePrefix startCode )
        {
            ArgumentNullException.ThrowIfNull( buffer );
            ArgumentNullException.ThrowIfNull( startCode );

            return buffer.IndexOf( startCode.Value ) < 0 ? buffer : throw new ArgumentException( "contains prefix" , nameof( buffer ) );
        }

        public static bool ContainsPrefix( byte[] buffer , RtpStartCodePrefix startCode )
        {
            ArgumentNullException.ThrowIfNull( buffer );
            ArgumentNullException.ThrowIfNull( startCode );

            return buffer.IndexOf( startCode.Value ) >= 0;
        }

        public static byte[] RemovePrefix( byte[] buffer , RtpStartCodePrefix startCode )
        {
            ArgumentNullException.ThrowIfNull( buffer );
            ArgumentNullException.ThrowIfNull( startCode );

            var index = buffer.IndexOf( startCode.Value );

            if ( index >= 0 )
            {
                return new ReadOnlySpan<byte>( buffer , 0 , index + 1 ).ToArray();
            }

            return buffer;
        }
    }
}
