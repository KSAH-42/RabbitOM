using System;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;

namespace RabbitOM.Net.RtspV2.Transports
{
    public sealed class RtspsTransport : ITransport
    {
        private readonly SslStream _stream;

        public RtspsTransport( Socket socket , string hostName )
        {
            _stream = new SslStream( new NetworkStream( socket ) , true , OnValidateCertificate , null );
            _stream.AuthenticateAsClient( hostName );
        }

        private static bool OnValidateCertificate( object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return sslPolicyErrors == SslPolicyErrors.None;
        }

        public void Send( byte[] buffer , int offset , int count )
        {
            _stream.Write( buffer , offset , count );
            _stream.Flush();
        }

        public async Task SendAsync( byte[] buffer , int offset , int count , CancellationToken cancellationToken )
        {
            await _stream.WriteAsync( buffer , offset , count , cancellationToken );
            await _stream.FlushAsync( cancellationToken );
        }

        public int Receive( byte[] buffer , int offset , int count )
        {
            return _stream.Read( buffer , offset , count );
        }

        public async Task<int> ReceiveAsync( byte[] buffer , int offset , int count , CancellationToken cancellationToken )
        {
            return await _stream.ReadAsync( buffer , offset , count , cancellationToken );
        }

        public void Close()
        {
            _stream.Close();
        }

        public void Dispose()
        {
            Close();
        }
    }
}
