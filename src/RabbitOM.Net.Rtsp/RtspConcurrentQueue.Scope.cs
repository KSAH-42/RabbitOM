using System;

namespace RabbitOM.Net.Rtsp
{
    using RabbitOM.Threading;

    public partial class RtspConcurrentQueue<TElement>
    {
        public sealed class Scope : IDisposable
        {
            private readonly RtspConcurrentQueue<TElement> _queue;

            public Scope(RtspConcurrentQueue<TElement> queue)
            {
                _queue = queue ?? throw new ArgumentNullException(nameof(queue));
            }

            public void Dispose()
            {
                if ( _queue.Items.Count > 0 )
                {
                    _queue.EventHandle.TrySet();
                }
                else
                {
                    _queue.EventHandle.TryReset();
                }
            }
        }
    }
}
