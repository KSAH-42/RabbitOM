using System;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public sealed class RtspStateMethod
    {
        private readonly Action _handler;

        public RtspStateMethod( Action handler )
        {
            _handler = handler ?? throw new ArgumentNullException( nameof( handler ) );
        }

        public void Invoke()
        {
            _handler();
        }
    }
}
