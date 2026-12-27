using System;
using System.Threading;
using System.Threading.Tasks;

namespace RabbitOM.Net.RtspV2.Transports
{
    public interface ITransport : IDisposable
    {
        int Receive( byte[] buffer , int offset , int count );

        Task<int> ReceiveAsync( byte[] buffer , int offset , int count , CancellationToken cancellationToken );

        void Send( byte[] buffer , int offset , int count );
        
        Task SendAsync( byte[] buffer , int offset , int count , CancellationToken cancellationToken );

        void Close();
    }
}
