using System;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public sealed class RtspStateMethod<TResult>
    {
        private readonly Func<TResult> _handler;

        public RtspStateMethod( Func<TResult> action )
        {
            _handler = action ?? throw new ArgumentNullException( nameof( action ) );
        }

        public TResult Invoke()
        {
            return _handler();
        }
    }
}
