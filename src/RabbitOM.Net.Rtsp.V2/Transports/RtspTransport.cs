using System;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace RabbitOM.Net.RtspV2.Transports
{
    public sealed class RtspTransport : ITransport
    {
        private readonly Socket _socket;

        public RtspTransport( Socket socket )
        {
            _socket = socket ?? throw new ArgumentNullException( nameof( socket ) );
        }

        public void Send( byte[] buffer , int offset , int count )
        {
            _socket.Send( buffer , offset , count , SocketFlags.None );
        }

        public async Task SendAsync( byte[] buffer , int offset , int count , CancellationToken cancellationToken )
        {
            await _socket.SendAsync( new ArraySegment<byte>( buffer , offset , count ) , SocketFlags.None , cancellationToken );
        }

        public int Receive( byte[] buffer , int offset , int count )
        {
            return _socket.Receive( buffer , offset , count , SocketFlags.None );
        }

        public async Task<int> ReceiveAsync( byte[] buffer , int offset , int count , CancellationToken cancellationToken )
        {
            return await _socket.ReceiveAsync( new ArraySegment<byte>( buffer , offset , count) , SocketFlags.None , cancellationToken );
        }

        public void Close()
        {
            _socket.Close();
        }

        public void Dispose()
        {
            _socket.Dispose();
        }
    }
}
