using System;
using System.Threading;
using System.Threading.Tasks;

namespace RabbitOM.Net.RtspV2.Transports
{
    public interface IChannel : IDisposable
    {
        event EventHandler Opened;

        event EventHandler Closed;

        event EventHandler Aborted;

        event EventHandler Faulted;

        event EventHandler<RtspMessageEventArgs> MessageReceived;




        bool IsOpened { get; }

        bool IsFaulted { get; }




        void Open();

        void Close();

        void Abort();

        void SendMessage( RtspInterleavedMessage interleavedData );

        RtspResponseMessage SendMessage( RtspRequestMessage request );



        Task OpenAsync();

        Task CloseAsync();

        Task AbortAsync();

        Task SendMessageAsync( RtspInterleavedMessage interleavedData , CancellationToken cancellationToken );

        Task<RtspResponseMessage> SendMessageAsync( RtspRequestMessage request , CancellationToken cancellationToken );
    }
}
